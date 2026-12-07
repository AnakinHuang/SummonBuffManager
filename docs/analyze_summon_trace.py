"""Read-only III-B.4b-1 analysis of existing III-B.4a ENTRY exports.

Isolated onset coincidence is evidence, never a logical summon count or
permission to create a mapping. No game access, mutation or remote lookup.
"""
import argparse
from collections import Counter, defaultdict
from dataclasses import dataclass, field
import math
from pathlib import Path
import re

ROW_LIMIT = 4096
SAMPLE_LIMIT = 7200
GAP = 2
OUTPUT_LIMIT = 256
ENTRY = re.compile(r"\[SBM\]\[HUD\]\[ENTRY\] trace=(\d+) (.*)$")


def fields(line):
    return dict(re.findall(r"(\w+)=([^\s]+)", line))


@dataclass
class Trace:
    number: str
    header: dict
    rows: list = field(default_factory=list)
    footer: dict = field(default_factory=dict)
    malformed: bool = False


def read_traces(lines):
    current = None
    for line in lines:
        match = ENTRY.search(line)
        if not match:
            continue
        number, body = match.groups()
        data = fields(body)
        if data.get("schema") == "III-B.4a-entry":
            if current is not None:
                yield current
            current = Trace(number, data)
        elif current is not None and number == current.number:
            if data.get("result") == "complete":
                current.footer = data
                yield current
                current = None
            elif "sample" in data:
                if len(current.rows) == ROW_LIMIT:
                    current.malformed = True
                else:
                    current.rows.append(data)
    if current is not None:
        yield current


def nonnegative_int(value):
    n = int(value)
    if n < 0:
        raise ValueError("negative integer")
    return n


def validate(trace):
    if trace.malformed or not trace.footer:
        raise ValueError("incomplete or oversized trace")
    h, t = trace.header, trace.footer
    if h.get("reason") not in ("window-complete", "manual-stop") or h.get("reason") != t.get("reason"):
        raise ValueError("trace did not finish normally")
    samples = nonnegative_int(h["samples"])
    rows = nonnegative_int(h["rows"])
    if not 1 <= samples <= SAMPLE_LIMIT or rows != len(trace.rows) or rows > ROW_LIMIT:
        raise ValueError("invalid sample/row totals")
    if nonnegative_int(t["samples"]) != samples or nonnegative_int(t["rows"]) != rows:
        raise ValueError("header/footer totals disagree")
    if nonnegative_int(h["dropped"]) or nonnegative_int(t["dropped"]):
        raise ValueError("dropped rows; cannot infer isolated onsets")
    previous = 0
    for row in trace.rows:
        sample = nonnegative_int(row["sample"])
        if not 1 <= sample <= samples or sample < previous:
            raise ValueError("unordered/out-of-range sample")
        previous = sample
    if not any(r.get("kind") == "slots" and r.get("sample") == "1"
               and r.get("baseline") == "True" for r in trace.rows):
        raise ValueError("missing initial baseline")
    return samples


def analyze(trace):
    """Return per-trace candidate rows and ambiguity counts, or fail closed."""
    samples = validate(trace)
    events = defaultdict(list)
    identities = {}
    previous_counts = {}
    seen = set()
    for row in trace.rows:
        kind = row.get("kind")
        sample = int(row["sample"])
        if kind == "slots":
            continue
        if kind not in ("buff", "projectile"):
            raise ValueError("unknown observation kind")
        type_id = nonnegative_int(row["type"])
        key = row["key"]
        if type_id == 0:
            raise ValueError("invalid type identity")
        identity = (kind, type_id)
        if identities.setdefault(identity, key) != key:
            raise ValueError("type identity changed inside trace")
        before = nonnegative_int(row["before"])
        after = nonnegative_int(row["after"])
        record_key = (sample, kind, type_id, row.get("minion"), row.get("sentry"))
        if record_key in seen:
            raise ValueError("duplicate aggregate row")
        seen.add(record_key)
        aggregate_key = record_key[1:]
        if before != previous_counts.get(aggregate_key, 0):
            raise ValueError("aggregate count continuity broken")
        previous_counts[aggregate_key] = after
        if sample == 1 or before != 0 or after == 0:
            continue
        # Unknown identities and invalid weights block isolation instead of
        # being discarded and making a competing known candidate look unique.
        if kind == "buff":
            events[sample].append(("buff" if key != "unknown" else "block", key))
            continue
        if row["minion"] not in ("True", "False") or row["sentry"] not in ("True", "False"):
            raise ValueError("invalid projectile flags")
        if row["minion"] != "True" or row["sentry"] == "True":
            continue
        weight = float(row["weightAfter"])
        invalid = nonnegative_int(row["invalid"])
        if invalid or not math.isfinite(weight) or weight < 0 or key == "unknown":
            events[sample].append(("block", key))
        elif weight > 0:
            events[sample].append(("projectile", key))

    # Consecutive onset samples within GAP form one cluster. A burst with
    # several onsets is ambiguous, even if one attractive pair appears inside.
    clusters = []
    for sample, entries in sorted(events.items()):
        if not clusters or sample - clusters[-1][-1][0] > GAP:
            clusters.append([])
        clusters[-1].extend((sample, kind, key) for kind, key in entries)
    evidence = defaultdict(list)
    counts = Counter()
    ambiguous_examples = []
    for cluster in clusters:
        first, last = cluster[0][0], cluster[-1][0]
        if first <= 1 + GAP or samples - last < GAP:
            counts["edge"] += 1
            continue
        buffs = [(sample, key) for sample, kind, key in cluster if kind == "buff"]
        projectiles = [(sample, key) for sample, kind, key in cluster if kind == "projectile"]
        if (any(kind == "block" for _, kind, _ in cluster) or
                len(buffs) > 1 or len(projectiles) > 1 or last - first > GAP):
            counts["ambiguous"] += 1
            if len(ambiguous_examples) < OUTPUT_LIMIT:
                ambiguous_examples.append(tuple(cluster[:16]))
        elif len(buffs) == len(projectiles) == 1:
            bs, buff = buffs[0]
            ps, projectile = projectiles[0]
            evidence[(buff, projectile)].append((bs, ps))
            counts["isolated"] += 1
        else:
            counts["unmatched"] += 1
    by_buff = defaultdict(set)
    by_projectile = defaultdict(set)
    for buff, projectile in evidence:
        by_buff[buff].add(projectile)
        by_projectile[projectile].add(buff)
    result = []
    for (buff, projectile), observations in sorted(evidence.items()):
        conflict = len(by_buff[buff]) > 1 or len(by_projectile[projectile]) > 1
        status = "conflicted" if conflict else "repeated-isolated" if len(observations) >= 2 else "single-isolated"
        result.append((buff, projectile, status, observations))
    return samples, result, counts, ambiguous_examples


def report(path):
    found = accepted = 0
    print(f"Source: {path}")
    with Path(path).open(encoding="utf-8-sig", errors="strict") as source:
        for trace in read_traces(source):
            found += 1
            try:
                samples, rows, counts, ambiguous_examples = analyze(trace)
            except (ValueError, KeyError, OverflowError) as exc:
                print(f"trace={trace.number} session={found} rejected: {exc}")
                continue
            accepted += 1
            print(f"trace={trace.number} session={found} samples={samples} "
                  f"isolated={counts['isolated']} ambiguous={counts['ambiguous']} "
                  f"unmatched={counts['unmatched']} edge={counts['edge']} "
                  f"pairs={len(rows)} shown={min(len(rows), OUTPUT_LIMIT)}")
            for buff, projectile, status, observations in rows[:OUTPUT_LIMIT]:
                # Bound the printed example list while retaining the total.
                examples = ",".join(f"{b}:{p}" for b, p in observations[:8])
                print(f"buff={buff} projectile={projectile} evidence={status} "
                      f"observations={len(observations)} samplePairs={examples}")
            for cluster in ambiguous_examples:
                detail = " ".join(f"{sample}:{kind}:{key}" for sample, kind, key in cluster)
                print(f"ambiguous_onsets={detail}")
    print(f"accepted={accepted}/{found}; candidate evidence only; no automatic mapping or logical counts")
    return accepted > 0


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("trace", type=Path, nargs="+")
    args = parser.parse_args()
    results = [report(path) for path in args.trace]
    raise SystemExit(0 if all(results) else 1)
