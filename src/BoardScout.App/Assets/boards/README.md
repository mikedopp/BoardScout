# Board profiles

BoardScout draws any motherboard from what Windows or Linux reports. A board with a profile here gets more. Each slot is drawn under the name printed on the board, empty slots and ports show up, and the upgrade planner knows which slots are slow and which ports share lanes.

Each board is one `.json` file. To add a board, copy `asrock-b550m-steel-legend.json`, fill it in from the board's manual, and restart BoardScout. You don't need to change any code. The slot layout page and the M.2 or SATA sharing table in the manual have most of what you need.

## Fields

| Field | What it is |
|---|---|
| `name` | The board's full name, shown on the Overview. |
| `match` | Text that appears in the board name the firmware reports, such as `"B550M Steel Legend"`. The first file that matches is used. |
| `source` | Where the facts came from, for the next person to check. |
| `socket`, `chipset` | The labels printed on the CPU socket and the chipset heatsink. |
| `memoryPrefix` | Added before the memory slot names Windows reports (`A1` becomes `DDR4_A1`). |
| `m2` | The M.2 sockets, in the order they sit. Use `"key": "E"` for a Wi-Fi socket. |
| `slots` | The PCIe slots, in the order they sit. |
| `order` | The printed names of the M.2 sockets and PCIe slots, top of the board to bottom. |
| `sata` | `prefix` (such as `SATA3_`), the number of `ports`, and the `side` that runs them. |
| `fanHeaders` | The fan header names. A name with `WP` or `PUMP` in it is marked as a pump header. |
| `headers` | Other headers as `["NAME", "what it's for"]`. |
| `rearIo` | The back-panel ports: `detail`, `facts` and `note`. |
| `notes` | Lines shown under the board. A note can be plain `text`, or `when` a socket name plus a `used` line and an `empty` line. |

Each M.2 socket and PCIe slot has these fields:

| Field | What it is |
|---|---|
| `id` | A short unique id, such as `pcie2`. |
| `silk` | The name printed on the board. |
| `side` | `cpu` or `chipset`: which one its lanes come from. Drives and cards are matched to sockets by the side Windows says their lanes come from. |
| `lanes` | The number of lanes it has (1, 2, 4 or 16). An x1 slot only takes x1 cards. |
| `detail`, `note`, `facts` | What the empty slot says. `facts` are `["Label", "Value"]` pairs. |
| `usedNote`, `usedNoteMode` | What a part found in the slot says. The modes are `replace` (the default), `before` (the line goes before the part's own note), `ifNone`, and `keep`. |
| `shares` | The ports this socket turns off when it holds something, such as `["SATA3_5", "SATA3_6"]`. |

The file may contain `//` comments and trailing commas. If a file doesn't read, BoardScout leaves it out and draws that board from what was detected.
