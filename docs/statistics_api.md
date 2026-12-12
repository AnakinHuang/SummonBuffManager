# SBM read-only statistics / SBM 只读统计

Call `Mod.Call` on the client game thread. SBM returns a fresh snapshot of up to 15 display rows. Match rows by ID. For example, `Summons.Slots` can include fractions, while `Summons.Count` counts minions. `Buffs.Requested` shows the setting and `Buffs.Actual` shows the loaded value of `Player.MaxBuffs`. They can differ until you reload or when another mod requests more slots.

在客户端游戏主线程调用，按 ID 读取最多 15 项统计。`Summons.Slots` 是占用的召唤栏位，可以有小数。`Summons.Count` 是召唤物数量。改完 Buff 上限后，配置值和当前实际容量可能不同。想知道这一局有多少格，看 `Buffs.Actual`。

## Reading rows / 读取统计

- `GetBuffStatisticsApiVersion` and `GetStatisticsApiVersion` both return 1.
- `GetBuffStatisticsRowsV1` and `GetStatisticsRowsV1` return the same five columns in a fresh `string[][]` (ID, localized section, label, formatted value and tooltip). The result is empty on a dedicated server, in the main menu or without an active local player.
- When `GetStatisticsApiVersionV2` returns 2, use `GetStatisticsRowsV2` for a sixth column, `ValueState`. See [Statistics V2](api_statistics_v2.md). Use the [public API](api_public_standard_v1.md) when you need numbers for calculations.
- The six original IDs keep their relative order. The other nine rows cover free buff slots, free minion slots, minion slot usage and six priority settings or observations. The preview lists at most two known target names in ascending ID order. It does not predict the order in which minions will be dismissed.

## Live Mod Config

In [PostSetupContent](../Common/LiveConfigCompatibility.cs), SBM checks for LMC. If `GetReadOnlyPanelApiVersionV2` returns 2, SBM calls `RegisterReadOnlyPanelV2` with both row providers. With a V1-only host, it uses `RegisterReadOnlyPanel` and `GetBuffStatisticsRowsV1`. SBM works on its own if LMC is absent or rejects registration. Settings that require a reload stay out of the editor.

安装 LMC 后，SBM 优先注册 V2 面板。旧版 LMC 只支持 V1 时，SBM 会注册 V1 面板。没装 LMC 或注册失败也能单独查看统计。其他模组要在 Buff 栏显示自己的统计，请看 [Status Buff API](status_buff_api.md)。

## Window and chat / 窗口与聊天栏

`ToggleBuffStatistics` and `PrintBuffStatistics` start unbound. The window starts closed. Drag, lock or reset it. Its maximum size is 480x520 and opacity starts at 75% (10-100% in steps of 5%). Layout is saved locally in `statistics-layout.json`. Hover over clipped text to read the full value. If the viewport is too small, the window waits for more space. When it has the pointer, SBM's group controls ignore that click or scroll.

Use `/sbmhud stats` to print the same rows and `/sbmhud api` to run a local API check after the world update. Repeated requests are combined and cleared on world unload. The HUD reports the window as visible only after a recent draw in a valid context.

统计窗口默认关闭，打开窗口和输出统计的快捷键都需要自己绑定。也可以用 `/sbmhud stats` 在聊天栏查看同一组数据，用 `/sbmhud api` 检查本地接口。
