# Changelog

## 2.18.1 (2026-11-30)

### Added
- A 240 mm water cooler among the parts to try in Try upgrades.
- **Remove cooler**, beside the processor in 3D and in the planner panel.
- Take a part back out of the plan: each step has a ✕, and a planned part you click can be taken out with **Take it out of the plan** or the Delete key. Clicking it again leaves it where it is.
- A **Power supply** check in the plan: what your parts draw now and with the plan, and the supply size that leaves room. When the plan needs more, it adds "Check the power supply" as a step.
- **Look under cards** in the 3D planner. Graphics cards also turn see-through while you hold an M.2 drive.

### Changed
- New 3D models for the tower cooler: dark fins, two lit fans, copper pipes.
- A planned cooler turns see-through when you point at the processor.
- No more prices or totals, in the planner or the exported upgrade report. Both carry a quiet note: a best guess, subject to change.

### Fixed
- In 3D, the M.2 socket behind a graphics card could not be seen or used.
- New readings arriving during a drag no longer snap the part back: the board redraws after you drop it.

## 2.18.0 (2026-11-29)

### Added
- Try upgrades on the Overview, in 2D and 3D. Pick up a graphics card, SSD or memory stick and drop it in another slot, or drag a suggested part in from the tray. Each slot lights up to show whether the part fits there: best spot, fits, fits but slower, a swap, or won't fit (for example, a graphics card in an x1 slot or an SSD in the Wi-Fi slot). The plan lists the steps and a rough total cost. A planned cooler stands on the processor as a tower cooler. Undo, Start over, and Back to my PC put the real board back.
- Board profiles can say which ports share lanes. On the B550M Steel Legend, M2_2 turns SATA3_5 and SATA3_6 off, and moving the drive out frees them again.
- On a board without a profile, the planner works with the parts it found and the memory slots, and says that free slots and lane sharing aren't known.
- Board profiles are now data files in `Assets\boards`, one JSON file per board. To add a board, fill in a file from its manual (slots, which side runs each one, shared ports, and headers); no code change is needed. `Assets\boards\README.md` describes the fields. The B550M Steel Legend moved to a file and draws exactly as before.

### Fixed
- Upgrade ideas no longer suggest a graphics card that is no faster than the one already installed.

## 2.17.0 (2026-11-29)

### Added
- Microsoft Store package (`Build-Store.ps1`). The Store edition keeps its data in its package folder and does not offer a restart as administrator.

## 2.16.1 (2026-11-28)

### Fixed
- A USB hard drive with its own power supply (a desktop drive) is estimated as a 3.5-inch drive, not as a portable one.
- The USB 2 half of a USB 3 hub no longer says only the socket's USB 2 wires made contact: it is meant to be there.

## 2.16.0 (2026-11-27)

Sockets, fan headers and liquid coolers.

### Added
- **Processor socket**, as the firmware names it: on the processor on the Overview, and in the PC details. Linux needs root.
- **Liquid coolers and USB fan/pump controllers**: coolant temperature, pump and fan speeds, duty, flow and every other value the device reports, as a part on the Overview with live readings. Windows reads the devices LibreHardwareMonitor supports; Linux reads the kernel's cooler drivers.
- **More coolers through liquidctl** (optional, Windows and Linux): when `liquidctl` is on PATH, BoardScout asks it for status only, never to change a setting. With administrator or root rights only a copy in a system folder is run.
- **Fan speed setting** (PWM percent) beside a header's speed, when the sensor chip reports it (Windows).

### Changed
- Connections opens on the flat map again, with its drive streams and live dots; 3D is a switch beside the search box.
- A board's printed fan headers stay listed when fan readings exist.
- A board with no fan readings says so instead of drawing no fan headers.

## 2.15.0 (2026-11-25)

The board stands up: the Overview, Topology and Connections in 3D.

### Added
- **The Overview board in 3D** (Windows app and browser dashboard). The same board, the same slot names and the
  same readings, as a model you can turn: the processor under its lid, memory sticks standing in their slots, the
  graphics card with its fans, the chipset heatsink, M.2 drives, SATA ports with their cables, the pin headers and
  the rear I/O shroud. Drag to turn it, right-drag (or Shift-drag) to slide it, scroll to zoom, double-click empty
  board to go back to the first view. Hovering and pinning a part work as before, and so does the inspector.
- **Readings you can read.** Names and live numbers ride above the parts as flat tags that always face you: the
  processor's load, temperature and watts, the graphics card's temperature and watts, a busy drive's read and
  write rates, a busy network adapter's speeds, memory sticks, fans with a reading, and anything worth a look.
  Zoom in, hover or pin a part to see the tags of the rest.
- **Topology in 3D** (Windows app and browser dashboard). The same tree, with every link drawn as a pipe as thick
  as the lanes it carries, so the chipset's shared uplink looks like the narrow place it is. The bus and its
  bandwidth sit on each pipe; hovering a block shows the same card as before. It has the same 2D / 3D switch
  (bottom left) and the same fall-back.
- **Connections in 3D** (Windows app and browser dashboard). Every device is a block on a wide floor, the CPU at
  the back and each group running forward in its own column, so the whole map fits one look instead of a long
  page. A block rises with the traffic through it, dots run along the pipes toward the CPU (reads, downloads) and
  away from it (writes, uploads), and busy devices carry a tag with their live rates. A click opens the same
  details panel, search lights up and dims the same devices, and a search result flies the view to it. The 2D / 3D
  switch sits beside the search box. Crawlers stay on the flat map.
- **Heat you can see.** A part that reports a temperature (the processor, the graphics card, the chipset, memory
  sticks with a sensor) glows from teal through amber to red as it warms. A part with no reading does not glow.
- **Busy links light up.** A drive or network adapter that is moving data lights its trace, and dashes run along it.
- **2D / 3D switch** at the top right of the board; the choice is remembered. The board opens in 3D where the
  browser can draw it. Where it can't (no WebGL, or the graphics driver stops it) the flat board shows instead and
  a line says why. `overview.html?view=2d` or `?view=3d` picks one for a single visit.
- Keys in 3D: arrows turn and tilt, `+` and `-` zoom, `.` and `,` step through the parts, Enter pins, Home resets.

### Notes
- The 3D view draws only when something changes or a trace is flowing, so it does not load the processor it is
  showing. With motion turned off in Settings nothing animates.
- The flat board is unchanged and still the one a screen reader walks part by part.
- Uses three.js 0.187.0 (MIT), bundled in `Assets/vendor/three` and loaded only when the 3D view is first shown.
  The part models are in `Assets/vendor/board3d/parts.glb`.
- Checked in Edge on a real graphics card through the browser dashboard. Not yet checked: the Windows app's own
  window by hand, Firefox and Safari, the Linux and macOS editions on their systems, and a PC without a graphics
  driver (the fall-back to 2D is covered only by reading the code path).

## 2.14.0 (2026-11-21)

Each memory stick says what it is, how old it is, and how hot it runs, when it can.

### Added
- **Memory sticks read their own SPD chip** (Windows app, run as administrator). Each filled memory slot on the
  Overview board now shows the stick's temperature, who made the module and its memory chips, when it was made
  (with its age), and its serial. Sticks with a temperature sensor report it live: every DDR5 stick (its SPD5118
  hub has one) and DDR4 sticks that carry a TSOD chip, mostly server and some high-end kits. A stick without
  one says so instead of showing a made-up number, and a maker that left the date or serial blank is shown as
  "not recorded".
- The temperature includes the stick's own alarm limit and, on DDR5, whether it has tripped.

### Fixed
- **Linux: a driver's module comes from the kernel.** BoardScout now follows the kernel's own link from a driver
  to its module (`/sys/bus/<bus>/drivers/<driver>/module`) before guessing from the name, so a driver whose
  module is named differently (`i801_smbus` is in `i2c_i801`) is never called built in. The PCI screens already
  followed the device's link; this covers the network adapters' driver fact and any later caller. Checked on a
  real Ubuntu machine (kernel 7.0.0-44) against `lspci -k` and `lsmod`.

### Notes
- Reading is read-only: BoardScout never writes to a stick's SPD.
- Without administrator rights the slot says how to get the reading rather than guessing.
- The DDR5 and DDR4-with-sensor paths are covered by unit tests only; the test PC has DDR4 without a sensor.

## 2.13.1 (2026-11-21)

No change to what you see.

### Changed
- The driver engine (the hardware scan, the driver check and its resolvers, the download cache and the scan
  models) is now kept as its own engine and copied in. Its C# lives in `src/BoardScout.App/Services/DriverCore`
  with a `SOURCE.txt` naming the engine version; the scripts stay in `src/BoardScout.App/Drivers`. Fixes to the
  driver engine are made there and synced in, not edited here.
- Scans now also read each device's installed-driver list and full device list into the scan model (the scan
  file always held them).

## 2.13.0 (2026-11-20)

What is inside your phones.

### Added
- **Phones screen (Windows app).** A card for each Android phone, tablet, or TV that adb can reach: its name,
  plates for the chip (with its cores and their top speeds), memory, storage, display (resolution and refresh
  rate), and Android version (with One UI and the security patch date on a Galaxy), and meters for battery
  level, battery temperature, and storage used. Where the phone reports them, as Samsung phones do, the
  battery meter also shows its capacity against new and its charge cycles, and the card says when the battery
  was first used. Checked against a real Galaxy S23 Ultra and a real Fire TV. Common Galaxy model numbers and
  flagship chips are shown by the names they are sold under.
- **Only when asked.** Nothing is read until you press **Read phones**; one press runs one read-only command
  per device and is never repeated by itself. No serial number, IMEI, account, app list, message, or file is
  read, and nothing on the device changes. It needs adb (Google's Android platform-tools) on PATH, USB
  debugging on, and this PC allowed on the phone's screen; the screen says which of those is missing.
- Privacy mode shows a device by maker and model instead of the name its owner gave it.
- `Ctrl+9` opens Phones; the Scan Log, now the tenth screen, is `Ctrl+0`.

### Notes
- Read on real hardware so far: an Amazon Fire TV. The Samsung-only figures (One UI version, battery capacity
  against new, charge cycles) are built from how Galaxy phones report them and have not yet been read from a
  real Galaxy.
- The Linux and macOS editions and the browser dashboard do not have this screen.
## 2.12.0 (2026-11-20)

The Windows app's own window: a rebuilt command bar, header instruments, and tables.

### Changed
- **Command bar.** The top-right buttons are one family now: one filled action (**Scan now**), the
  **Upgrade planner**, and two menus (**Drivers**, **More**), each with an icon, the same height and corners,
  and text drawn by the same renderer as the rest of the window (the old buttons spaced letters badly, as in
  "D rivers"). Menu buttons have a drawn chevron and stay lit while their menu is open. Disabled buttons are
  plainly disabled instead of faded copies.
- **Cancel takes Scan's place** while a scan, driver check, or download runs, so the row no longer shifts
  sideways, and a line of the accent colour sweeps under the header in place of the green Windows progress bar.
- **The header fits the window.** Title, detail line, and instruments share one left edge and reflow as the
  window is resized: the command bar folds to icons (names stay in tooltips and for screen readers) and a long
  board name ends in an ellipsis instead of running under the buttons. The smallest window is 1180 x 700
  (was 1440 x 780), so BoardScout fits a 1280 x 720 screen.
- **Spec plates.** Under the board's name, a row of plates names the rig's headline parts from its scan:
  processor with cores and threads, graphics card, memory with sticks and speed, total storage, and Windows.
  They replace the single line of small text. In a narrow window the details drop first, then plates from
  the right; the tooltip keeps the full text.
- **The health and privacy chips moved to the status bar**, so the title row is the rig's name, the version,
  and the command bar, and nothing else.
- **Header instruments.** CPU load, memory, temperature, and network are each a level meter whose lights
  climb through the reading's colours and ease to each new value, with a light held at the recent high; the
  figure with a line of detail (the peak, memory free, upload); and a graph of the last minute and a half
  whose line takes the colour of its height, with a mark held at the highest point. The CPU instrument adds a
  column of lights per thread with a cap at each one's recent high; the network one has a meter column each
  for download and upload and draws download above its graph's centre line and upload below. They are
  readouts: nothing on them looks like a control. Clicking one opens the screen that explains its reading.
- **Tables.** Drivers shows words instead of codes ("Update available", "Check by hand", "Microsoft Update
  Catalog", "Graphics"); statuses, drive health, and Efficiency priorities are coloured pills; Storage shows
  how full each drive is as a bar of cells; sizes are right-aligned; a row with no official page shows a plain
  dash, not a dash dressed as a link; and no row is highlighted until you pick one.
- **Status bar.** One quiet line with a dot for how the last action went (working, done, failed), and plain
  links at the right.
- **Menus** have a rounded highlight, no empty icon gutter, and their shortcuts listed. **More** gains
  **Settings and help**.
- "Pimp My Build" is now the **Upgrade planner**, the name its report already had.

### Added
- **Keyboard.** `F5` scan, `Esc` cancel, `Ctrl+1` to `Ctrl+9` for the screens, `Ctrl+E` export, `Ctrl+O`
  import, `Ctrl+U` upgrade planner, `F1` settings and help, and `Alt` plus the underlined letter of each
  button. They work from inside the web views too, except `Esc`, which stays with the page there (it unpins a part or clears a search). Every header button shows a focus ring when reached by
  keyboard, and `Down` opens a menu button's menu.
- **The window remembers** where it was closed (screen, size, maximized or not), and comes back from the
  tray the way it left instead of always maximized.
- **Per-thread CPU load** in the live telemetry, read from the counters Windows keeps for each processor.

### Fixed
- Efficiency ran each suggestion and its "Next:" step together on one clipped line; the two now wrap as
  separate lines.
- The Scan Log was an empty box until something ran; it now says what will appear there.
- The build script carries settings and scans forward from the newest earlier build that actually has
  scans, so a build opened once with an empty data folder no longer hides the real one.
## 2.11.0 (2026-11-16)

- Windows drive health incorporates recent disk faults and unexpected removals from the System log when Windows can associate the event with a drive's recorded identity.
- Storage tooltips show lifetime I/O and mechanical cycle counts when the drive reports them.
- A disk fault logged while Windows is still attaching the drive counts for that drive. Unexpected removals (often a USB drive pulled without ejecting) are rated watch rather than warn.

## 2.10.0 — 2026-11-14

Drive health on Linux and macOS.

### Added
- **Drive health (Linux and macOS).** The browser dashboard reads every drive once a day too, with the same engine as
  Windows: smartctl when smartmontools is installed, plus what the system knows on its own (lsblk and the kernel's
  drive temperatures on Linux, `diskutil` and macOS's own SMART verdict on a Mac). Readings are kept in the data
  folder's `DriveHealth`, one line per drive, and judged from their whole history.
- **Storage › Drives** (both editions' dashboard): **Health** and **Life** columns, findings on hover. They appear once
  a drive has at least one reading.
- **`boardscout --drive-health`** reads every drive now and prints each one's verdict and findings. SMART needs root,
  so this is the one command meant for sudo: `sudo boardscout --drive-health` writes into your own data folder (not
  root's) and hands the files back to you, so the dashboard you run without sudo shows it. Exit code 3 when a drive
  needs acting on.
- Efficiency on Linux lists drive findings that need doing something about, and says when every drive was locked
  out (no root yet).
- Settings › Daily drive health reading in the dashboard (both editions); smartctl and lsblk in Dependencies.

### Changed
- The drive-health engine now reads Linux and macOS disks as well as Windows ones (lsblk, `diskutil`), and Android
  devices' flash wear for apps that ask it to; BoardScout itself reads only this computer's drives.

### Notes
- Without root a Linux reading has each drive's temperature and free space but no SMART counters; the verdict says
  "Needs root to read".
- The macOS half is checked against sample `diskutil` output only; it hasn't run on a Mac.

## 2.9.0 — 2026-11-14

Drive health over time.

### Added
- **Drive health (Windows).** Once a day BoardScout reads every drive's own counters through smartctl (when
  smartmontools is installed) and Windows' storage counters, and keeps each reading in `Data\DriveHealth`, one line per
  drive. Each drive is judged from its whole history: today's figures (SMART status, NVMe critical warnings, wear,
  spare blocks, media errors, pending and replaced sectors, temperature against the drive's own limit, unsafe
  power-offs, head parks, the last self-test, Windows' verdict) and what changed between readings (a damage counter
  that grows, the hour counter going backwards, spare blocks dropping, written per day, wear per year).
- **Storage tab:** Drive health and Drive life columns for every volume, with the findings on hover.
- **Suggestions and the health chip** include drive findings that need doing something about.
- **More › Read drive health now**, and Settings › Daily drive health reading (on by default).
- The version pop-out's Dependencies list where smartctl was found, or that it wasn't.

### Notes
- Drives are known by model and serial number, never by letter or disk number, so a USB drive keeps its history when
  it comes back under another letter.
- USB drives need BoardScout started as administrator to be read. Sleeping hard disks are left asleep.
- The Linux and macOS editions don't read drive health yet (added in 2.10.0).

## 2.8.1 — 2026-11-12

Display fixes from a page-by-page look at 2.8.0.

### Fixed
- **Network tile (browser dashboard).** Download and upload no longer get cut off: they sit side by side while they
  fit and one above the other in a narrow tile or on a phone.
- **One size for one drive.** The browser dashboard's drive cards and tables now count sizes the way Windows
  Explorer, the Windows app and the "What fills a drive" card do (a "512 GB" drive reads 476 GB everywhere). Drives
  of 1 TB and up read in TB (7.28 TB, not 7452 GB).
- **One unit for network speed.** The Windows window's Network tile now reads in Kbps and Mbps, like the board's
  Ethernet part, the Connections map and the browser dashboard. It used to read in KB/s.
- **What fills a drive.** Used space that couldn't be read shows as hollow cells and has its own line in the legend;
  Other is tan. Both used to be dim grey, close to each other and to free space. The card in the browser dashboard
  no longer shows a scrollbar it doesn't need.
- **Overview (browser dashboard).** In a narrower pane the first-run hint is no longer half covered by the lane
  legend; the legend shows once the hint is dismissed.
- **Small grey text** (sidebar sub-labels, helper text, "Disabled", section labels) is lighter, so it meets the
  usual 4.5:1 contrast.
- **Drivers.** The Kind column reads "BIOS", "Graphics", "Network" and "Storage" instead of the raw lowercase codes.
- **Efficiency.** The nearly-full warning no longer talks about SSD performance on drives that aren't SSDs.
- **Topology.** A wide tree now spreads its rows to use the height of the pane instead of sitting small at the top.

## 2.8.0 — 2026-11-12

An untested macOS build.

### Added
- **BoardScout for macOS (untested).** The Linux edition now also builds for Macs (`osx-arm64` for Apple silicon,
  `osx-x64` for Intel) and reads the Mac with Apple's own tools: `system_profiler`, `sysctl`, `diskutil`, `df`, `mount`,
  `ifconfig`, `netstat`, `arp`, `scutil`, `vm_stat`, `ioreg` and `sw_vers`. None of them needs sudo. Model and chip,
  unified memory or memory slots, drives (APFS containers left out), volumes, USB, screens, network, Wi-Fi, Bluetooth,
  live processor, memory, network and disk load, and the macOS version fill the same views as on Linux. It was written
  from Apple's documented formats and published sample output, and **has not run on a Mac**. See
  [docs/macos.md](docs/macos.md).
- On a Mac, What fills a drive offers the startup disk and drives under `/Volumes` (not macOS's own VM, Preboot and
  Update volumes) and sorts with Mac rules (`/Applications` and Homebrew are Apps, `~/Library/Caches` is Caches).
- `Build-Linux.ps1` builds the two Mac runtimes too and writes a separate `macos-SHA256SUMS.txt`. The Mac binaries
  are signed ad hoc (Apple silicon won't start an unsigned program), and the script checks each one for the signature.
  They aren't notarized.

### Fixed
- **What fills a drive counts the room Windows files really take.** Compressed and sparse files count what they hold
  on the drive, not their listed size, and a file under the `Windows` folder that has two names (WinSxS and System32
  share thousands) is counted once; the summary says how many extra names it skipped. On a test PC, System data went
  from 60.7 to 53.4 GB. To learn a file's link count, files under `Windows` are opened for their attributes only: no
  data is read. The page now says BoardScout never reads a file's contents (instead of never opening a file).
- With Windows animations turned off, the cell bar never drew its final, sorted state. A nearly empty drive now gets
  at least one cell.
- A `tmp`, `temp` or `cache` folder inside a developer or app folder (an npm package named `tmp`, the `/tmp` inside a
  container image) stays Developer or Apps instead of counting as a cache.
- A server listing (the `find` command) marks every line, so a file name with a line break in it can't pass for an
  extra entry, and `ionice` is only used where the server has it.

### Changed
- The storage scanner gets macOS rules.
- The bundled engines now have plain names: `Drivers` (the driver engine; the portable folder keeps it beside
  `BoardScout.exe`), `Shell/orb`, `Assets/vendor/cellbar`, `vendor/drivestream`, `vendor/crawler` and
  `Services/StorageScan`.
- The Mac tests use documentation addresses (192.0.2.x) instead of home-network ones.
- 14 new tests that feed the Mac parsers made-up output in Apple's formats and build every view from it, and 2 for
  the marked listing: 148 Windows and 127 Linux/Mac.

## 2.7.0 — 2026-11-12

What fills a drive on Linux too.

### Added
- **Storage › What fills a drive in the Linux edition.** The drive list offers each real filesystem (never /proc, tmpfs,
  snap images or container layers), and a reading stays on that filesystem: it stops at other mount points. Linux has its
  own rules: `/usr`, `/lib`, `/boot`, `/etc` and `/var/log` are System data; `/opt`, `/snap`, `/usr/local` and container
  and VM storage are Apps; `/var/cache`, `/tmp` and `~/.cache` are Caches; `~/.local/share/Trash` is Trash. A folder
  named `usr` on a data drive is just a folder. Symlinks aren't counted.
- Run as an ordinary user, folders that account may not open can't be counted; the summary says how much that was and
  that running as root counts it.

### Changed
- "Used" is now the drive's size minus all of its free space, so the room Linux keeps for root isn't taken for files
  nobody could read.
- `.cache` folders count as Caches on Windows too.
- 4 new Linux tests (which mounts are offered, a listing sorted by the Linux rules, the listing command): 148 Windows and
  111 Linux.

## 2.6.1 — 2026-11-12

Fixes for 2.6.0's Storage view, and a launcher opening an old build.

### Fixed
- **A launcher started an old BoardScout.** Launchers that pick the newest build in `dist\` found 2.5.0 there, so 2.6.0
  never opened from them, and that copy started with no settings and a full rescan. `Build-Portable.ps1` now also writes
  `dist\BoardScout-<version>-<runtime>\` and carries settings and scans forward from the newest earlier one there (never
  its WebView2 cache).
- **The Storage tab gave the drive list too little room.** "What fills a drive" sat in a fixed 470 px card with an empty
  band under its legend, and on a smaller window the drive list shrank to its header. The card now follows the height
  of what is on it (and grows when Cache folders found is opened), always leaving the drive list room for a few rows.
  The browser dashboard's card does the same.
- Regular expressions that read SSH and kernel text now have a one-second time limit (found by a code scan).
- **A page that opened during a read offered to start one.** In a second window or tab, "What fills a drive" showed the
  first drive and Read the drive while a read was running, and pressing it stopped that read. It now shows the drive being
  read, Stop, and how full the drive is.

### Changed
- WebView2 SDK 1.0.4191.47 → 1.0.4314.35.

## 2.6.0 — 2026-11-12

The Storage tab shows what fills a drive.

### Added
- **What fills a drive** (Windows, in the window and in the browser dashboard). Pick a drive and press Read the drive:
  BoardScout reads the folder names and sizes and draws the whole drive as a bar of small cells. While it reads, the cells
  take the colour of what was just found; when it finishes they sort into blocks, largest first, and free space stays dim.
  A legend gives the size of Apps, Developer, Photos, Movies, Documents, Music, System data, Caches, Trash and Other.
- **It says what it couldn't read.** Windows reports how much of the drive is used; BoardScout shows that number and how
  much of it was protected or in use and so could not be read, and skips cloud-only files that take no room.
- **Cache folders found** lists the largest cache folders (Temp, browser and shader caches, npm) with their sizes.
  BoardScout only reads: it never opens, moves or deletes a file, and it will only start on a drive root, never a folder.
- Privacy mode hides user names in the paths shown while it reads and in the cache list.
- `BOARDSCOUT_SNAPSHOT_STORAGE=1` makes `--snapshot` also read the system drive and save `storage-reading.png` and
  `storage-fill.png`.

### Notes
- The Linux edition does not have this view yet: it needs its own rules for what counts as a cache or system data.
- 4 new tests (buckets, cancel, drive matching, drive roots only): 148 Windows and 98 Linux.


## 2.5.1 — 2026-10-29

Four fixes from an outside review. Each has a test that fails on 2.5.0.

### Fixed
- **A portable Windows build no longer copies itself to a remote machine as an agent.** The portable exe is a single
  file with `Assets`, `Shell` and the driver engine's folder beside it, so the copy arrived without its pages. Only the standalone
  build (content packed inside) is copied now; with the portable build, Machines offers the standalone build from
  the release or from beside BoardScout, as it does for other builds it doesn't have.
- **Driver downloads can't return the wrong cached installer.** The cache was keyed on file name and size, so two
  drivers named `setup.exe` of the same size shared one entry. Each URL now has its own folder under `Downloads`
  (named for the URL), a cached file is reused only when the server's size and modified time still match, and a
  download is written to a `.part` file first so a cancelled one is never mistaken for a finished one.
- **Privacy mode hides what was already gathered.** A machine checked before privacy mode was switched on kept its
  name, title, fullest-disk path and check details in the page; they are hidden each time the page is sent now, along
  with user names in `/home/…` and `C:\Users\…` paths, addresses and e-mails (also in the error details).
- **Two dashboards on one PC keep their own login.** `--serve` dashboards on different ports shared one cookie name,
  and the browser kept only the last key; the name now includes the port.

## 2.5.0 — 2026-10-16

The Linux edition shows where the power goes too.

### Added
- **Power table and Power right now on Linux.** The plan's Power section and the Overview's At a glance show the
  same breakdown as on Windows, built by the same code, with every row marked by how it was found:
  - **measured**: the processor package, its cores, and Intel's built-in graphics, from the processor's energy
    counters (`/sys/class/powercap`, Intel RAPL, which AMD processors use too; or the amd_energy driver), as the
    energy added between two readings; the graphics card from its driver (amdgpu, nouveau, xe); and a Corsair
    HXi or RMi power supply on the kernel's corsair-psu driver, with its rails;
  - **worked out**: everything in the package but the cores (and built-in graphics), and with a reporting power
    supply, "everything else" as its output minus the rows above;
  - **estimate**: each drive the PC powers, from an NVMe drive's own power table (its Identify data, asked
    through `/dev/nvmeN`; read-only) or typical figures for its kind, scaled by how busy it was;
  - **at most**: what bus-powered USB devices ask their ports for;
  - **no reading**: the motherboard and fans, and the processor with the reason (Linux lets only root read its
    energy counters, the kernel publishes none, or the first reading is still a second away).
  Linux keeps the energy counters and NVMe controllers from other users, so started without sudo the
  processor shows "no reading", NVMe drives use typical figures, and the plan says what root adds.
- Linux drive cards on the Connections map carry the **Power (estimate)** line.
- `--plan-json` and `--selftest` on Linux sample power across their one-second window.

### Changed
- Where the processor counts the memory's energy (RAPL's DRAM domain), the table shows a **Memory** row, marked
  as an estimate: most processors work it out from the memory traffic. The unmeasured row is then "Motherboard
  and fans".
- With built-in graphics reported separately, "Everything but the cores" says it leaves the graphics out.
- On an AMD APU, amdgpu's slowPPT and fastPPT (the whole chip's power) never count as a graphics card in the table.
- "Biggest power user right now" is gone from the Linux plan's Power section: the table replaces it.
- The power breakdown, drive facts, and the NVMe power-table reader are shared by both editions; the Windows
  capture walk moved to `PowerBudget.Windows.cs`.

### Docs
- README: new "What it's for" and "How to use" sections, a current Overview screenshot (privacy mode on, with
  Power right now), and the status line and download table name this version.

## 2.4.0 — 2026-10-16

Where the power goes: measured, worked out, estimated, and "at most", kept apart.

### Added
- **Power table** at the top of the optimization plan's Power section. Every row says how its number was found:
  - **measured**: the processor package; its cores (Ryzen's per-core energy counters added up, or Intel's and
    Ryzen 7000's own cores reading); a Ryzen 3000/7000 SoC rail or Intel's built-in graphics where the processor
    reports them; the graphics card; and a power supply with a USB link (Corsair HXi/RMi/AXi, MSI), with its
    +12 V, +5 V, and +3.3 V rails;
  - **worked out**: everything in the package but the cores (memory controller, fabric, I/O, built-in graphics)
    when the processor doesn't report a SoC rail (Ryzen 5000G and most others), a rail's volts times amps, wall
    power from the power supply's reported efficiency, and, with a reporting power supply, "everything else"
    (motherboard, memory, fans, USB, regulator losses) as its output minus the rows above;
  - **estimate**: each drive the PC powers, from an NVMe drive's own power table (idle, busy, and sleep watts from
    its Identify data, read without administrator rights) or typical figures for SATA SSDs, 2.5- and 3.5-inch hard
    drives, and portable drives with their USB bridges, scaled by how busy the drive was over the last second.
    Drives with their own power supply aren't counted and are named;
  - **at most**: what bus-powered USB devices (other than drives) ask their ports for;
  - **no reading**: the motherboard, memory, and fans (no sensor on the board measures them), and the processor
    when BoardScout isn't running as administrator, each with the reason.
  The total is what the power supply delivers when it reports that, otherwise the measured and estimated rows
  added up, with one sentence on what it leaves out. USB's "at most" never joins it.
- **Power right now** on the Overview's At a glance: the same breakdown, live every second (the processor's and
  power supply's splits shown, drive and USB detail on the plan's table; hover a row for how it was found). The
  processor's live label and inspector also show its package power.
- Drive cards on the Connections map carry a **Power (estimate)** line with the range BoardScout estimates from.
- `--plan-json` now reads the sensors and drive activity across its one-second sample, so the printed plan has
  the power table too.

### Changed
- Sensor hardware that reports only power (a power supply) stays in the sampling list after discovery.
- The Power section's summary leads with the total; its USB sentence says drives are included.
- "Biggest power users right now" is gone from the Power section: the table replaces it.

## 2.3.0 — 2026-10-15

The version button is an orb in the Windows app too.

### Changed
- **Version button**: the four-colour chasing border is gone. The version now sits on the orb badge
  (aurora), the same badge the browser dashboard shows, drawn natively with GDI+ (
  `OrbBadge` in `UI/Orb/`). The orb says what BoardScout is doing:
  - **thinking** (fast swirl, pulsing glow) while a scan, driver check, or driver download runs, and while the
    cached scan loads at startup;
  - **success** (a mint pop for 1.6 s) when it finishes;
  - **error** (red, with a wobbling edge) after a failure, until the next run or a click on the badge.
  Motion off (in Settings or in Windows) holds the orb still; glass off draws the pill flat and opaque; high
  contrast draws it in system colours. Click, Enter, Space, and screen readers still open the version pop-out.

### Added
- `--snapshot` also writes `version-states.png`: the version badge in each state, cropped from the window and
  enlarged 3x.
- Tests check that the window's aurora colours match the browser dashboard's `orb-badge.css` in every state.

### Fixed
- Release builds are deterministic (`ContinuousIntegrationBuild`): the exe, its embedded debug info, and the
  source link map record `/_/` instead of the folder the build ran in.
- The bundled DriveStream copy is 1.1.1, whose header no longer names a folder on the PC it was built on.

## 2.2.0 — 2026-10-15

A new Overview, and a quieter header and rail.

### Changed
- **Overview, redrawn.** The board now looks like a board: solder mask, mounting holes, the socket and memory
  slots, the M.2 and PCIe slots top to bottom, the chipset with its SATA ports, and the headers along the edge.
  Parts are colored by whose lanes feed them (blue for the CPU, violet for the chipset), dashed when empty, with
  an amber dot when something is worth a look. Lane widths sit on each slot; CPU load and temperature, memory in
  use, the chipset and graphics temperatures, the graphics card's power, and drive and network traffic update live.
  - The panel beside it opens on **At a glance**: healthy, or what is worth a look (click one to find it on the
    board), notes about the board, the system's details, and how old the parts are. Hover a part for its status,
    its details, and a plain sentence on what it suits; click to pin it; Esc or a click on the board goes back.
  - **ASRock B550M Steel Legend**: every slot, port, and header carries the name printed on the board (M2_1,
    PCIE3, SATA3_2, CHA_1…), empty ones included; a drive in M2_2 shows SATA3_5 and SATA3_6 as off; the Wi-Fi
    card shows in M2_3 under its own name.
  - The Windows app and the browser dashboard (Linux edition, `--serve`, Machines) now show the same Overview:
    the shared view `Assets/overview.html`, fed the same payload. The Windows app's own GDI board map is gone.
- **Header**: four live gauges (CPU load and network with a sparkline of the last 40 readings, memory and
  temperature with a meter) instead of seven tiles, and a chip that says *Healthy* or how many things are worth a
  look (it opens Efficiency). One primary button (Scan now); driver checks and downloads moved into a **Drivers**
  menu, import and export into **More**. The browser dashboard's header matches.
- **Navigation rail**: slimmer, an icon per screen, what each screen does as its tooltip, and a keyboard focus
  ring. The permanent intro and Quick start text are gone; Quick start moved to Help in the browser dashboard.
- **Efficiency** in the Windows app lists the same items as the Overview and the browser dashboard: the
  optimization plan's fixes plus the inventory's suggestions.

### Added
- `BoardScout.exe --snapshot DIR` renders the window off-screen (glass on, a part pinned, glass off) to PNGs and
  exits; nothing is read from the screen. Combine with `--data DIR` to keep test runs out of your own settings.

## 2.1.0 — 2026-10-12

### Added
- **Drive details on the Connections tab**: besides read/write speed, IOPS and queue, a selected drive now shows:
  - busy %;
  - **time per request** for reads and writes (Windows' disk counters: total read/write time per request over the
    last second, in µs or ms);
  - the average request size;
  - its fastest read and write since BoardScout opened;
  - bytes read and written since BoardScout opened and since Windows started.

  Works in the Windows app, in `--serve`, and for Windows machines on the Machines tab.
- The per-disk sample carries the counters' read and write time (`DISK_PERFORMANCE` ReadTime/WriteTime), and the
  live disk array grows from 6 to 10 values. Older dashboards ignore the extra values; the Linux edition sends 6 and
  hides the new rows.

## 2.0.0 — 2026-10-11

Machines: any Linux or Windows machine you reach with SSH.

### Added
- **Machines** (a tab in the Windows app and in the Linux edition's dashboard; guide in
  `docs/remote.md`). It lists every `Host` in `~/.ssh/config` plus machines you add (`user@host`,
  `host:port`, an optional key file and folder). **Open dashboard** signs in with your SSH keys, copies
  this exact version of BoardScout into a folder on the machine (only when the copy there is missing or
  its SHA-256 differs), starts it there serving that machine only, and shows its full dashboard
  through the same SSH connection: in a window of its own in the Windows app, in a new tab in a
  browser. Closing it ends the connection, and BoardScout stops on the machine. **Check** and **Check
  all** run BoardScout once on each machine and show support status, updates waiting, security checks
  that didn't pass, slow links, the fullest filesystem, CPU temperature, and the top fixes; with two or
  more checked, a table compares them.
  - Keys only: SSH runs with `BatchMode`, so it never prompts and BoardScout never sees a password.
    New host keys are shown as fingerprints to compare, and trusted ones go in BoardScout's own
    `known_hosts`; a changed host key is refused. Windows' OpenSSH refusing a key file that another
    account can read is explained, with two fixes (limit the file to you, or use Git's ssh).
  - Machines it can open: Linux on x64, Arm64, 32-bit ARMv7, and musl (Alpine); Windows 10, 11, and
    Server 2019 or later (Windows on Arm through x64 emulation). macOS, BSD, and 32-bit systems are
    named as unsupported.
  - The build a machine needs comes from this program itself, a file beside it, or the project's build
    folder; otherwise **Get** downloads it from this version's GitHub release and keeps it only if it
    matches the release's checksum file.
  - One SSH connection per open dashboard carries both BoardScout there and the tunnel. On Windows,
    those SSH processes end with BoardScout even if it crashes; the copy on the machine also stops by
    itself after three idle minutes.
  - From a terminal: `--machines`, `--check NAME|all` (JSON), `--connect NAME`, with `--trust` and
    `--key FILE`.
- **Windows browser dashboard.** `BoardScout.exe --serve` serves this PC's dashboard to a browser without
  the window (`--listen`, `--port`, `--no-browser`); it's also what a Windows machine runs when opened
  over SSH. Overview board, Topology, Connections with live traffic and the plan, Drivers with
  **Check drivers** and links to official pages, Storage, Efficiency, System, and the Scan Log, built
  from the same map, hardware inventory, and sensors as the app.
- **Linux builds for more machines:** `linux-arm` (32-bit Raspberry Pi OS), `linux-musl-x64` and
  `linux-musl-arm64` (Alpine), beside `linux-x64` and `linux-arm64`.
- **Linux updates waiting** for dnf (from its cached package lists), zypper, pacman (against the last
  sync), and apk, and Alpine's installed packages on the System view.
- `--summary-json` (both editions) prints the machine's one-line health summary; `--data DIR` uses
  another data folder for one run.

### Changed
- The browser dashboard's server, engine, and shell are shared by both editions (`src/BoardScout.App/Web`,
  `Shell`); the Linux edition keeps its own half (`Hub.Linux.cs`). Each dashboard's access cookie now
  has its own name, so several dashboards on 127.0.0.1 (this one and remote ones through tunnels) don't
  sign each other out.
- The Windows app includes ASP.NET Core (Kestrel) for agent and `--serve` modes, and its settings
  gain glass opacity and blur for the browser dashboard.
- The Windows version pop-out lists the Machines page's dependencies (ssh, known_hosts, remote folders,
  the GitHub releases host) and says that BoardScout keeps no credentials.

### Tested
- Windows app → Linux (Ubuntu 26.04, Dell OptiPlex 3050) over SSH with Git's ssh: the first open copied
  BoardScout (51 MB) and the dashboard opened in the app's own window; closing the window stopped it
  there. Checks from the Machines tab and from `--check`; `--connect` in a browser; ending BoardScout
  abruptly ended its SSH connection and the copy on the machine. Windows' ssh refusing a key file with a
  leftover account's permissions was explained, and switching to Git's ssh from the card worked.
- Windows `--serve` and agent mode on this PC: the board, live tiles, Machines tab, access key (401
  without it), and per-agent cookie.
- 93 Windows and 76 Linux unit tests.
- Not tried: opening a Windows machine over SSH, the Linux edition as the one opening other machines,
  the host-key trust flow, the GitHub download, and the arm, Arm64, and musl builds on hardware. The
  dnf, zypper, pacman, and apk readers were checked against their documented output only.

## 1.10.0 — 2026-10-11

BoardScout for Linux.

### Added
- **The Linux edition** (`src/BoardScout.Linux`, guide in `docs/linux.md`): one program, `boardscout`, that
  serves the dashboard to your browser and reads everything from the kernel's own files. Nothing needs
  root. It shows the same views as Windows (the shared Topology, Connections, and System pages run
  unchanged through a small bridge) plus its own Overview board, Drivers, Storage, Efficiency, and Scan
  Log, in Liquid Glass with opacity and blur settings, a solid fallback for reduced transparency and high
  contrast, and the orb on the version button.
  - **Connections** from `/sys`: Intel (PCH over DMI) and AMD chipsets, PCIe links now against their best,
    every USB controller, hub, and port, with the firmware's USB 2/USB 3 socket pairing (sockets counted
    once, unwired ports left out, a USB 3 bridge that came in on the USB 2 wires flagged), USB port
    over-current and failed-start cards, SATA links with each drive's own maximum, firmware, and spin
    speed from its IDENTIFY data (never the serial), NVMe, SD/eMMC, monitors with their EDID names,
    Bluetooth, bridges and VPNs, and the same router, mesh, and LAN naming as Windows. Live traffic,
    Live drives, search, and Find more devices work as on Windows.
  - **Optimization plan** for Linux: USB ports and drives (UAS or bulk-only), lanes and the chipset link,
    memory placement from udev's copy of the firmware tables (no root), interrupts counted per device
    for 10 seconds without root, USB power from the devices' own descriptors, battery, the processor's
    power policy, and a Linux section: restarts owed after updates, swap, failed services, full
    filesystems, kernel taint, and unmitigated processor flaws.
  - **System** for Linux: a personality verdict ("The Homelab Hero" when Plex, libvirt, Tailscale, and
    friends run), distribution support dates (Ubuntu, Debian, Mint and other Ubuntu/Debian
    derivatives, RHEL rebuilds, Fedora; rolling releases), updates waiting from a simulated `apt`
    upgrade, a security check (Secure Boot, TPM, firewall, automatic updates, processor flaws, newest
    kernel, SSH password logins), packages (dpkg, rpm, pacman, snaps, Flatpaks), package history, and
    systemd timers and cron jobs.
  - **Check firmware** asks fwupd which BIOS, SSD, and device firmware updates are waiting; they also show
    under Efficiency. Nothing is downloaded or installed by BoardScout.
  - **Eject** for USB drives through udisks: unmounts each filesystem, then powers the drive off, and says
    why when Linux refuses.
  - Serves only this computer unless started with `--listen`; every request needs the access key printed
    at start. A second launch opens the running dashboard. `--install` adds an app-menu entry (user-level),
    `--stop-when-closed` stops when the last tab closes, and `--selftest DIR` writes every view's data to
    files for checking a machine over SSH.
  - `Build-Linux.ps1` builds linux-x64 and linux-arm64: a standalone binary, a portable `.tar.gz` (with the
    executable bit set even when built on Windows; it unpacks to a `-portable` folder so it can't collide
    with the standalone binary), and checksums. 70 tests in `tests/BoardScout.Linux.Tests`.

### Changed
- The Windows app's network probe, network discovery, SMBIOS reader, and drive-model check are split into
  shared code plus Windows-only parts, so both editions use the same router, mesh, LAN-naming, speed-test,
  memory-advice, and privacy code. The Windows map and plan were compared before and after: identical
  apart from what changes from minute to minute (devices on the network, signal, interrupt rates).
- The Topology view uses where a device really attaches (integrated, CPU lanes, or chipset) when the scan
  says so; Windows scans don't, and keep the old layout.
- Memory advice says "The firmware lists them in the first slot", not "Windows lists them".

## 1.9.0 — 2026-10-08

Search, Eject, and drives that don't say what they are.

### Added
- **Search** on the Connections map (Ctrl+F or `/`): finds cards by name, kind (HDD, SSD, NVMe), or any
  detail value (USB ID, firmware, link speed, disk number). Matches stay lit on the map while the rest dim;
  arrow keys move through the list, Enter jumps to one (closing the list and focusing its card), Shift+Enter
  shows them all, Esc clears. A map refresh keeps the search, so a drive plugged in while you search for
  it lights up.
- **Eject** on every external USB drive, in its details and on its Live drives card: the Safely Remove
  request the taskbar sends. One click arms it, a second sends it. The card says "safe to unplug" only when
  Windows confirms; then the button is gone, so a stopped drive can't be ejected again, and the map
  re-reads at once. A refusal says why (a file open, a named program or service, administrator rights) and
  keeps the button for a retry. A drive Windows no longer lists, or can't look up, reports that nothing
  was ejected. A stopped drive shows as "Stopped · safe to unplug" instead of a problem device.
- **USB port problems** as their own warning cards: a port where something is plugged in but failed to
  start, tripped over-current, didn't get enough power or bandwidth, or sits behind too many hubs. These
  come from the hub itself, so they show even when Device Manager has no entry.
- USB controller details explain that a device missing from the map never made a connection.
- Unit tests (`tests\BoardScout.Tests`): drive type from model numbers, eject result messages.

### Fixed
- **USB drives whose bridge doesn't report a drive type** (many ASMedia/JMicron enclosures) were drawn
  with the SSD picture. The model number now decides when it's a known hard-drive or SSD family, and the
  details say it came from the model number; a drive that's still unknown gets a plain outline, never the
  NAND picture.
- Opening a drive's details before the first live reading arrived threw an error and left the panel
  half drawn.
- A USB device's "Hub port" said "(USB 2 port)" for the USB 2 half of a USB 3 socket, which read like a
  USB 2-only socket. It now says which connection the device came in on, and when a USB 3 device made
  contact only through the USB 2 wires. That warning now points at the cable and plug when the port is
  already USB 3.
- `Build-Portable.ps1` deleted the whole output folder, including the `Data` folder (settings and scans)
  of a BoardScout run from `build\portable` or `build\standalone`. It now keeps `Data`, and never puts it in
  the zip.
- BoardScout's own disk reads (refresh, live counters, idle checks) now step aside for an eject instead of
  holding a handle that would make Windows refuse it; ejects run one at a time.

## 1.8.0 — 2026-10-05

DriveStream: SSDs and NVMe drives as light moving through their NAND dies.

### Changed
- **Live drives: DriveStream for SSD/NVMe**. The flat board of blinking cells is replaced
  by a tilted grid of NAND dies with light streaks moving through it: reads (blue) leave a die, cross the
  controller and arc up to the PC; writes (amber) travel the other way and flash the die they land on. The number
  of streaks follows operations per second, their speed follows MB/s, their length follows the average I/O size
  (4 KB random reads are short sparks, large sequential transfers long ribbons), beads circling the controller
  show queued requests, and the controller glows with busy time. NVMe drives are drawn with 8 channels and SATA
  SSDs with 4. Which die a streak hits is random, since Windows doesn't report it. Hard drives keep the platter.
  The same picture appears in a drive's details on the map. It follows Motion and stops when the panel closes.
- Drives whose media type Windows doesn't report (some USB bridges) are tagged **Disk** instead of SSD.

### Added
- **Read and write history graph** on every Live drives card: reads in blue and writes in amber over the last 60
  live samples, on one shared scale, with the peak. A drive's details panel uses the same colors for disks.
- Per-disk **busy %** in the live samples, from the same zero-access disk counters (idle time over the
  interval). It drives the controller glow.
- The engine lives in `Assets/vendor/drivestream/drivestream.js`, built from the shared DriveStream source.

## 1.7.1 — 2026-10-04

- Crawler engine 2.1.0: the crawlers on the Connections map are now drawn as real spiders (abdomen and carapace,
  eight eyes, palps, three-part legs, each in its own color). Behavior on the map is unchanged; the engine's new
  reading, link-following and octopus modes aren't used in BoardScout.

## 1.7.0 — 2026-10-01

Crawler: spiders that crawl the Connections map and hunt bottlenecks.

### Added
- **Crawler crawlers** (Settings → *Crawler crawlers on the Connections map*: Off, 2, 4, 8; off by default).
  Procedural spiders with jointed legs walk over the map. Their feet plant on real device cards, summary pills,
  and buttons, and they ride along when the map scrolls.
- They hunt problems first: cards and pills for links running below what the device supports (and other
  warnings) get a pulsing red edge while a spider sits on them. Other cards they visit get a brief colored edge,
  and some get their name torn off and dragged away. Only the overlay draws this; the map itself is unchanged,
  and torn labels use the text already on screen, so privacy mode still applies.
- Move the pointer near a spider to shoo it. Spiders need Motion on and pause while the window is hidden.

## 1.6.0 — 2026-09-27

Live drives: every drive animated from its real activity.

### Added
- **Live drives** (Connections → *Live drives*): a card per drive, fastest bus first. Hard drives draw as a
  platter that spins faster with throughput and an arm that seeks at the measured operation rate, then
  parks after a few idle seconds; SSDs and NVMe drives draw as flash cells lit by real reads (blue) and
  writes (amber). Dots carry reads and writes between the drive and the PC, and each card shows read and
  write speed, operations per second, queue, and temperature where Windows reports it.
- The same live picture in the details panel when you click any drive on the map.
- It is driven by the disk counters BoardScout already samples
  for the map (no new requests to drives), follows the Motion setting, and stops when the panel closes or
  the tab is hidden; nine drives animating cost about 7% of one CPU core.

## 1.5.1 — 2026-09-27

Data safety: BoardScout now stays off phones and cameras entirely, and never questions a drive while it
is busy.

### Changed
- **Phones and cameras** (anything that copies files over MTP or PTP) are never sent BoardScout's one
  USB request, the power question; their cards say why.
- **Drives** are asked that question only when Windows' own read and write counters show them idle; a
  busy drive is skipped and asked on a later look, so a request never lands in the middle of a copy.
- **Drive temperature** is asked only of internal drives (SATA, NVMe, and similar), not USB drives or
  card readers.
- The plan points out a phone plugged in through a hub: Windows doesn't double-check files copied from
  a phone, so big copies are safest on a direct port with a good cable.
- The README has a **Data safety** section listing exactly what BoardScout reads from drives and
  devices, and what it never does.

### Notes
- A phone backup that came out damaged while BoardScout was running was checked byte by byte: the
  damage sat inside two USB 2 packets of the phone's own file transfer, a link the running version
  never touched. This release makes that boundary explicit.

## 1.5.0 — 2026-09-27

An optimization plan on the Connections map: where to plug things in, how to make every drive faster on
the port or slot it uses, whether memory sits in the right slots, what conflicts or takes the most
interrupt time, and what draws the most power.

### Added
- **Optimization plan** (Connections → *Optimization plan*), built from what the map just read. Every
  item says what to do and has a *Show on the map* link that highlights the cards it is about.
  - **USB ports:** each USB controller (the CPU's own or the chipset's), its USB 3 and USB 2-only
    ports, how many are free, and what is plugged into each (hubs list what hangs off them). USB 3
    devices stuck at USB 2 speed are called out with what limits them (on the test PC, a phone behind
    a USB 2 hub), and drives that share one hub link are noted.
  - **USB drives:** which already run at full speed (5 or 10 Gbps), which could run faster on a
    10 Gbps port or in a UAS enclosure, and write caching: *Better performance* for drives that stay
    on the desk (their own power supply, or behind a hub) and *Quick removal* for drives you carry.
  - **Inside the PC:** NVMe drives given fewer lanes than they support (on the test PC, the SN570 in
    the B550M Steel Legend's x2 M2_2 socket, with the x4 PCIE3 slot as the fix), whether the fastest
    drive has the CPU's own M.2 socket, the graphics card's link (a card wired for 8 lanes on a Ryzen
    5000G's PCIe 3.0 is expected, not a fault), everything sharing the chipset's uplink, and TRIM.
  - **Memory:** slots from the firmware's own table (SMBIOS): channels in use, speed against the
    modules' rating (XMP/DOCP/EXPO), mismatched kits, free slots, and on two-channel desktop boards
    whether two sticks sit in the slots boards recommend. On the test PC it found both sticks in
    A1/B1, where ASRock's manual recommends A2/B2.
  - **Conflicts and interrupts:** devices Windows reports a problem with (a resource conflict is code
    12), legacy interrupt lines shared by several devices, which devices use message-signaled
    interrupts, and interrupts and DPCs per second on every logical processor.
  - **Interrupt time per driver** (administrator): a 10-second Windows kernel trace of every
    interrupt and DPC, summarized by driver with its devices, its share of processor time, and its
    longest single run; runs over 1 ms, the kind that crackle audio, are flagged. Without admin, the
    button restarts BoardScout as administrator (Windows asks first), reopens the plan, and measures.
  - **Power:** what each USB device asks its port for, hubs without a power supply and what they
    carry, devices Windows has put to sleep, the graphics card's live power draw (and the CPU's, with
    admin and PawnIO), and battery state on laptops.
  - **Compatibility:** what kind of PC BoardScout sees (desktop, laptop, server, or virtual machine,
    from the firmware's chassis type) and what it could read on it.
- **Memory on the map:** a Memory band under the CPU with every slot, filled or empty, and each
  stick's size, speed, and part number.
- More card details: the hub port a USB device uses and whether that port is USB 3, how much current
  it asks for and whether it has its own power supply, whether Windows has put it to sleep, drive type
  (SSD or hard drive) and write caching for every drive, and each PCI device's interrupts.
- A **0.5 s** live refresh option (version button → Settings).
- `--plan-json` prints the plan (`--privacy` masks it; `--profile` adds the driver measurement when
  run as administrator).

### Changed
- Plugging in or removing a device redraws the map in about 0.7 s instead of 1.7 s: a first look
  0.4 s after Windows reports the change, and one more once changes have stopped for 2 s, since a
  drive's disk arrives a moment after its USB device.
- USB devices are asked for their power needs once per session, never on a timer.
- The map's side panels start below the header however tall it grows, and scrollbars are dark.

### Fixed
- The Connections header (summary, legend, Refresh) stayed on screen only for the first screenful of
  scrolling; it now stays however far down the map you go.

### Notes
- The plan is built locally. The interrupt measurement keeps its trace in memory and saves nothing.
- Windows can't say where a USB port is on the case, and many boards don't describe which USB 2 and
  USB 3 ports share a connector; BoardScout pairs them in port order, as common controllers do.

## 1.4.0 — 2026-09-27

Real names and real speeds on the Connections map: what your router, network, and the devices on it
are called, packets and disk operations per second, and an Internet speed test.

### Added
- **Your router's make and model.** Many routers put WPS device info in their Wi-Fi beacon; BoardScout
  reads it from the Wi-Fi card's scan list, even when this PC is on Ethernet (on the test PC:
  "TP-Link Deco BE63"). Without Wi-Fi it falls back to the name in the router's web certificate
  ("tplinkdeco.net" → TP-Link Deco), then to the maker of its network card.
- **Mesh units.** Every access point broadcasting your network is counted, each Deco-style unit is
  matched to its address on your network, and the map says which one is closest to this PC and how
  strong each signal is.
- **Windows' name for your network** ("Network 5", or the Wi-Fi name) and whether Windows treats it
  as Public or Private, on each adapter.
- **Devices on your network**, named where they say who they are (multicast DNS, NetBIOS, UPnP, your
  DNS server) and labeled by maker from their MAC address using the bundled IEEE registry: TVs,
  consoles, cameras, smart plugs, computers, servers, Raspberry Pis, and mesh units. **Find more
  devices** pings every address on your local network (on request) so quiet devices show up too.
- **Packets per second** on every network card, plus packets, discards, and errors since the adapter
  connected; network speeds now read in Mbps like link speeds and Internet plans.
- **IOPS and queue depth** for every drive (reads and writes per second, requests waiting).
- **Test my Internet speed** on the Internet card: latency, jitter, download, and upload against
  Cloudflare's public speed test, with a live readout while it runs and a note on whether your
  Internet or your link to the router is the limit. It runs only when clicked, stops after a few
  seconds or a data cap, and the Scan Log records it.
- The map opens at once and fills in names a few seconds later; toggling privacy mode no longer
  re-reads the hardware.
- `--connections-json --sweep` includes the device search.

### Privacy
- Privacy mode also hides device names, the router's own name for itself, and the Wi-Fi names it
  broadcasts; devices are shown by type and maker instead ("Vizio TV or streamer").

### Notes
- Only the Internet speed test and the public IP lookup leave your network. Naming uses standard
  local discovery (multicast DNS, NetBIOS, UPnP) and a TLS handshake with your router; nothing logs
  in to anything.

## 1.3.0 — 2026-09-27

A Connections map: every device in the PC, where it plugs in, the speed its link negotiated, and the
data moving through it, out through the router to the Internet.

### Added
- **Connections tab**, read live from Windows' device tree without admin rights: the CPU, the
  chipset and its shared uplink, each USB controller, hub, and port, SATA and NVMe drives, monitors,
  Bluetooth devices, and network adapters, each with the link it negotiated (PCIe generation and
  lanes, USB speed, HDMI or DisplayPort mode, Ethernet or Wi-Fi rate).
  - Links running below what the device supports are flagged with the likely reason. On the test
    PC it found a GeForce RTX 3050 at PCIe 3.0 x8 (the card supports 4.0 x16), a Crucial P3 Plus at
    PCIe 3.0 x4 (Ryzen 5000G APUs run their lanes at 3.0), and a WD SN570 given 2 of its 4 lanes.
  - USB 3 devices running at USB 2 speed are flagged. The USB 2 half of a USB 3 hub is labeled as
    such instead of being flagged.
  - Live data movement: dots flow along the real paths as disks read and write and as network
    traffic moves from the Internet through the router, the adapter, and the chipset to the CPU.
    Cards show live rates; the CPU, GPU, and chipset cards show temperatures when the sensors are
    readable.
  - Your network: the router's address, name, MAC, and round trip; DNS servers by name (Pi-hole is
    recognized); Wi-Fi network, signal, band, standard, link rate, and security; and whether
    Windows' own connectivity check sees Internet access.
  - **Look up my public IP** on the Internet card asks Cloudflare, only when clicked, and the Scan
    Log records that it did.
  - A details panel (QuickLiquid glass) with the link now versus its best, live traffic over the
    last minute, firmware and driver versions, capacity, and drive temperature where Windows
    reports it without admin rights.
  - The map redraws itself when a device is plugged in or removed, or the network changes.
  - Privacy mode hides MAC addresses, Wi-Fi network names and access points, IPv6 addresses,
    Bluetooth names that look like someone's ("Sam's AirPods"), and the public IP.
  - `BoardScout.exe --connections-json` prints the map's data; add `--privacy` to mask it.

### Fixed
- **The NET tile counted network traffic up to four times.** Windows lists packet-filter layers
  (WFP, QoS Packet Scheduler) as extra adapters that repeat the real adapter's byte counters, and
  BoardScout added them all. On the test PC one Ethernet adapter was counted four times. Only
  adapters with an IP address are counted now.
- **Topology kept animating after you left it.** A WebView2 on a hidden tab never learned it was
  hidden, so after one visit to Topology its animation ran on every other tab. Measured on 1.2.0:
  about 1.26 CPU cores (mostly the WebView2 GPU process) with the Overview tab showing. Web views
  on hidden tabs, and all of them while the window is minimized, are now paused.

### Changed
- Sidebar items shrink slightly on shorter windows so all eight fit.
- The version pop-out and README list Connections among the views that need the WebView2 Runtime.

## 1.2.0 — 2026-09-27

Privacy mode, so screenshots and exports can be shared without giving away who or where you are.

### Fixed
- **Exporting a scan as JSON shared the Windows owner's email and product ID.** Export copied the
  raw scan file, which records the Windows registered owner (often an email address) and the
  Windows product ID. JSON exports now always leave both out; nothing in a hardware report needs them.
- **Copy diagnostics could include your user folder path.** Diagnostics are meant for public issue
  reports, so they now always replace your PC name, user folder, serial numbers, email addresses,
  and MAC addresses with placeholders.

### Added
- **Privacy mode** (version button → Settings, or Ctrl+Shift+P). While it is on:
  - the header shows a purple **Privacy on** chip, so a screenshot shows it was taken masked;
    clicking the chip turns privacy mode off;
  - the System tab hides the installed-software, patch, and scheduled-task lists and shows their
    counts only;
  - the Scan Log shows `THIS-PC` for the PC name and `%USERPROFILE%` for your user folder;
  - the Storage tab shows `Volume D:` instead of volume labels you named yourself;
  - spec sheet exports say "This PC" and omit the PC name, machine ID, serial numbers, system UUID,
    and volume labels from the embedded scan data; JSON exports omit the same and stay importable.
- Scans on disk are unchanged; privacy mode only changes what is shown and exported.

### Changed
- The Topology view now receives hardware details only (no PC name, owner details, or serials).
- The Storage tab shows `Volume <letter>` when a volume has no disk model or label (it showed a blank).

## 1.1.0 — 2026-09-26

.NET 10, the QuickLiquid glass look, a UI that no longer freezes, and a System tab that tells the
truth about Windows support.

### Fixed
- **The window froze for about 5 seconds after every start.** The System tab asked WMI for the TPM
  on the UI thread; without admin rights that query times out after ~5 s. TPM is now read through
  TPM Base Services (~10 ms, no admin), and the whole System gather (~0.6 s) runs off the UI thread.
- **"TPM: Not detected" on PCs that have one.** Same cause: the WMI query fails without admin. This
  PC's TPM 2.0 now shows correctly.
- **The UI stuttered every second.** Sensor sampling (~80 ms) and the network adapter scan (~30 ms)
  ran on the UI thread each tick, and the sensor driver's first open (~0.6 s) blocked startup. All
  sampling now runs on a background thread. Measured on the release build: UI stalls in the first
  8 s went from 6 (~1.2 s total, recurring) to 2 (~0.2 s, only in the first 0.6 s).
- **Patches listed out of order.** Install dates were sorted as text, so 9/9/2026 came before
  12/1/2025. Dates are parsed and sorted as dates (ISO format in the table).
- **The ".NET SDKs" trait never appeared.** SDKs were counted from `dotnet --list-runtimes`, which
  never lists SDKs. Runtimes and SDKs are now read from the dotnet folders (x64 and x86).
- **Topology was blank without internet.** D3 loaded from d3js.org; it is now bundled.
- **The web views broke in read-only folders.** WebView2 kept its profile beside the exe; it now
  lives in the BoardScout data folder.
- **Topology showed one board's details on every board.** "M2_2 disables SATA 5/6", PCIE2/PCIE3,
  and the Key-E note were hard-wired for the ASRock B550M Steel Legend. They now appear only for
  that board; other boards get generic labels plus the slots their firmware reports.
- **Topology bus labels overlapped** under the CPU. Labels now sit on each link near its device.
- **FANS showed an amber "Fans idle" warning** when only the GPU fan was readable (it stops at idle
  by design). It now says what is missing ("Needs PawnIO" / "Needs admin").
- **Stale version strings:** spec sheets said "BoardScout v0.8.0", downloads sent a v0.8.0
  User-Agent, and every build zip was named 0.9.0. All now come from the real version.
- **Upgrade report assumed one PC:** it called every GPU "a massive upgrade from RTX 3050" and
  listed an Intel AX210 as your Wi-Fi card. It now uses the detected GPU, NVMe drive, and Wi-Fi card,
  and notes when an APU limits the x16 slot to PCIe 3.0. Spec sheets no longer call DDR5 "DDR4".
- **The version pop-out ignored clicks elsewhere** (it only closed on another version click or
  when the window lost focus). Clicking anywhere else or pressing Escape now closes it.

### Added
- **QuickLiquid glass.** The System tab's personality card and the Topology legend use real SVG
  refraction from QuickLiquid 0.1.2 (bundled, works offline). The System tab's task filter has a
  liquid tab indicator.
- **Liquid native UI.** The sidebar selection glides between destinations and stretches like a
  droplet; buttons, header tiles, the inspector, and cards get a glass sheen; zoom eases instead of
  jumping; topology links show flowing traffic, faster on wider buses.
- **Windows support that matches Microsoft's lifecycle pages** (checked 2026-09-26): Windows 10
  shows Extended Security Updates coverage through October 12, 2027, with the days left; Windows 11
  shows the end date for its version and edition (Home/Pro or Enterprise/Education), including 25H2
  and 26H1.
- **Windows 11 readiness** for Windows 10 PCs: TPM 2.0, UEFI Secure Boot, processor generation,
  memory, and system drive, each with a plain-language result. It is a quick check, not Microsoft's.
- **Sensor troubleshooting.** LibreHardwareMonitorLib 0.9.6 reads CPU, VRM, and motherboard fan
  sensors through the PawnIO driver, which it does not ship. The version pop-out now says whether
  PawnIO is installed and whether BoardScout is elevated, links to pawnio.eu, and can restart
  BoardScout as administrator.
- **Settings** under the version button: glass effects, motion, live refresh (1/2/5 s), and minimize
  to tray. Stored in `Data\settings.json`.
- **Copy diagnostics** (version, runtime, Windows build, WebView2, sensors, settings) for issue reports.
- **Standalone exe.** Releases now include a single `BoardScout-<version>-win-x64.exe` with everything
  inside, next to the portable zip. Both keep scans in a `Data` folder beside the exe.
- `crash.log` in the data folder when something unexpected happens, and a `--system-json` switch that
  prints the System tab's data.

### Changed
- .NET 8 → **.NET 10** (runtime 10.0.12). WebView2 SDK 1.0.2903.40 → 1.0.4191.47, System.Management
  10.0.2 → 10.0.12. The exe is ~20 MB smaller (the unused WebView2 WPF assembly is no longer shipped).
- The cached scan loads off the UI thread with source-generated JSON.
- Dark scrollbars; rounded glass cards replace square 1 px borders.
- Removed dead code (an unused GDI+ topology control and unused models).

### Known limitations
- Without PawnIO and administrator rights only GPU temperature and GPU fans are readable.
- Memory use is ~290 MB (was ~260 MB), mostly the newer WebView2 runtime and the glass engine.
- The Windows 11 readiness check covers common Intel Core and AMD Ryzen names; others show
  "check PC Health Check".

### Dependencies
- Added (bundled web assets): QuickLiquid 0.1.2 (MIT), D3.js 7.9.0 (ISC, previously loaded from a CDN).
- THIRD-PARTY-NOTICES now also lists LibreHardwareMonitorLib's own dependencies that ship inside the
  exe: BlackSharp.Core, DiskInfoToolkit, RAMSPDToolkit-NDD (MPL-2.0), HidSharp (Apache-2.0),
  System.IO.Ports and Mono.Posix.NETStandard (MIT).

## 1.0.0 — 2026-08-24

### Added
- **System tab**: new sidebar destination with WebView2-rendered dashboard showing OS personality analysis ("What Your OS Says About You"), build summary, .NET versions, installed patches, installed software, and scheduled tasks
- **OS personality verdicts**: automatic profiling based on OS version, patch discipline, installed software, and task scheduler — assigns a personality title (The Power Developer, The Reliable Holdout, The Battle Station, etc.) with emoji, traits, patch health, and actionable recommendations
- **Software inventory**: enumerates installed programs from registry (HKLM + WOW6432 + HKCU) with name, version, publisher, install date, and estimated size
- **Patch inventory**: lists all installed hotfixes from WMI with KB ID, description, install date, and installer
- **Scheduled task inventory**: parses `schtasks` output with category filtering (All / User / Microsoft / Windows)
- **.NET runtime detection**: lists CLR version, all installed runtimes via `dotnet --list-runtimes`, and .NET Framework version from registry
- **TPM and Secure Boot detection**: reads TPM spec version from WMI and Secure Boot state from registry
- **Search and sort**: all System tab tables support live search filtering and column-click sorting

### Changed
- **Board map spacing**: redistributed M2_3 WiFi (reduced height, moved up), M2_2 NVMe (moved up closer to chipset), PCIE3 x4, internal headers, and board identity positions for cleaner vertical spacing in the lower section; updated all circuit trace endpoints to match
- Sidebar navigation now has 7 entries (System added before Scan Log)

## 0.9.0 — 2026-08-23

### Changed
- **PCB-style circuit traces**: 9 Manhattan-routed traces replace plain lines on the board map — color-coded by bus type (blue=CPU-direct, teal=uplink, purple=chipset, orange=SATA) with 3-pass glow rendering and speed labels (DDR4-3200, PCIe×16, etc.)
- **Dot pattern background**: replaces grid lines with subtle dot matrix for a cleaner PCB aesthetic
- **Anti-aliased rounded toolbar buttons**: custom-painted `RoundedButton` control with GDI+ anti-aliased rendering replaces jagged Region-clipped buttons; hover and press states from theme colors
- **Larger board map typography**: label/small/title font minimums bumped by 1pt for readability at all zoom levels
- **Larger corner radii**: component boxes, dashed outlines, and port boxes all use softer rounding (7→12, 5→8, 6→10)
- **BoardScout brand mark** in Pimp My Build report footer

### Fixed
- DDR4-3200 trace label no longer overlaps fan header area (rerouted above at y=65)

## 0.8.0 — 2026-08-22

### Added
- **Pimp My Build button**: green-accent header button opens the upgrade planner report directly in the browser with Amazon and Newegg search links for each recommended component
- **Minimize to tray**: minimizing the window sends BoardScout to the system tray with a version-labeled icon; double-click or right-click "Open" to restore; right-click "Exit" to close
- **Version button animation rewrite**: rotating `LinearGradientBrush` (blue→red→yellow→green sweep, ~8 second revolution)
- **Feedback/report links**: "Report issue" link in status bar and version popout opens GitHub Issues

### Changed
- Header toolbar decluttered from 9 buttons to 6 with separator grouping: primary (Scan now + Pimp My Build), driver workflow (Check drivers + Download), data (Import + Export)
- "Data folder" and "Report issue" moved to status bar links
- Pimp My Build uses a distinctive green accent (`StyleFeatureButton`) to stand out from standard buttons

### Dependencies
- No new dependencies

## 0.7.0 — 2026-08-22

### Added
- **Version button**: animated Google chasing-colors button in the header showing the current version; click to see runtime info, dependencies, and requirements
- **Component ages**: System details panel now shows release date and age for CPU, motherboard, and GPU with color-coded severity (green < 3yr, amber 3-5yr, red 5yr+)
- **Upgrade planner export**: Export → Upgrade planner generates a self-contained HTML report showing component ages, best compatible upgrades for the detected motherboard/socket, estimated pricing, and a "pimped out" dream build summary
- **Legal files**: MIT LICENSE, THIRD-PARTY-NOTICES.md with dependency licenses and trademark attributions

### Dependencies
- No new dependencies

## 0.6.0 — 2026-08-22

### Added
- **Spec sheet HTML export**: Export → Spec sheet (.html) generates a self-contained shareable hardware summary with stats bar, component cards, storage table with color-coded usage, USB device chips, collapsible raw JSON, and print-friendly light theme
- Export dialog now defaults to spec sheet HTML (also still offers JSON)
- Spec sheet auto-opens in default browser after export
- **Real sensor readings via LibreHardwareMonitorLib**: CPU package temp, GPU temp, VRM temp, and per-fan RPMs from the Super I/O chip (Nuvoton NCT6779D on ASRock B550M) — replaces empty WMI MSAcpi/Win32_Fan queries
- Header bar TEMP now shows multi-zone: "CPU 52° · GPU 41° · VRM 38°"
- Header bar FANS shows named fans with RPM: "CPU Fan 1120 · Chassis Fan #1 780"

### Changed
- System.Management bumped from 8.0.0 to 10.0.2 (LibreHardwareMonitorLib dependency)

### Dependencies
- LibreHardwareMonitorLib 0.9.6 (MPL-2.0; originally listed here as MIT in error) — direct Super I/O, SMBus, GPU sensor access

## 0.5.0 — 2026-08-22

### Added
- D3.js v7 bandwidth topology (WebView2): hierarchical tree layout replaces GDI+ diagram, with bandwidth badges, color-coded nodes, and hover tooltips explaining each bus
- Live thermal monitoring via MSAcpi_ThermalZoneTemperature (root\WMI)
- Live fan speed reading via Win32_Fan
- Live network throughput (up/down) via NetworkInterface.GetIPStatistics()
- Live disk I/O via GetProcessIoCounters P/Invoke
- TEMP, FANS, NET live metrics in the header bar with color-coded thresholds

### Changed
- Color palette swapped to match the driver engine's HTML dashboard (deep navy base, blue/green/amber/red semantic colors)
- Scanner engine bumped to v1.0.0 (schema 2.0) with full board-layout collectors
- Build archive updated for 0.5.0

### Dependencies
- Microsoft.Web.WebView2 1.0.2903.40 (topology visualization)
- System.Management 8.0.0 (WMI thermal/fan queries)

### Verified
- Memory: XMP/DOCP rated-speed detection from DIMM part numbers
- PCIe topology: 36 devices mapped via Win32_PnPSignedDriver Location
- Expansion slots: Win32_SystemSlot enumeration (6 slots)
- Volumes: 8 drives with disk model/bus-type correlation
- Dead devices: ConfigManagerErrorCode scan
- Displays: WmiMonitorID EDID extraction
- USB devices: VID/PID parsing (22 devices)
- Form factor: micro-atx inferred from baseboard product name
- D3.js topology: renders real scan data with CPU-direct and chipset paths

## 0.4.0

- Interactive board map with zoom, pan, hover inspector
- Bandwidth topology diagram (CPU-direct vs chipset paths)
- Sidebar pill navigation (Overview, Topology, Drivers, Storage, Efficiency, Scan Log)
- Driver grid with official vendor update links
- Storage grid with usage percentage color coding
- Suggestion engine: memory XMP, low-space volumes, dead devices, BIOS age, stale drivers
- Live CPU and memory telemetry (1-second polling)
- Dark/light theme with DWM title bar integration
- Import/export scan JSON
- Headless CLI modes: --scan, --check-drivers
