# Microsoft Store listing draft: BoardScout

**Category:** Utilities & tools
**Price:** Free
**Privacy policy URL:** https://github.com/mikedopp/BoardScout/blob/main/store/PRIVACY.md (live only after a push)
**Website / support:** https://github.com/mikedopp/BoardScout  ·  https://github.com/mikedopp/BoardScout/issues

## Short description
See what is inside your PC: motherboard, slots, drives, drivers and operating system on one map.

## Description
BoardScout maps what is really inside your PC without opening the case.

It shows which slot and port each part sits in, the link speed it actually negotiated, whose lanes feed it,
how full your drives are, which drivers have a newer version at the maker's site, and how long your version of
Windows keeps getting patches. A plain-language plan suggests how to get more from the hardware you already have.

BoardScout never installs drivers or firmware. There is no account, no advertising and no analytics.

Some readings, such as CPU and motherboard fan sensors, need administrator rights, which this Store edition does
not use.

## Features (one per line in Partner Center)
- Motherboard map with slots, ports and negotiated link speeds
- Topology and connections views
- Driver check with links to official downloads
- Storage fill view and drive details
- Windows support and readiness information
- Privacy mode for screenshots and exports

## Search terms
hardware, motherboard, drivers, storage, system information

## Screenshots (docs/screenshots, all 1904 x 1041)
overview.png, topology.png, drivers.png, storage-fill.png, system.png

## Store logo
store/Assets/StoreIcon300.png

## Justification for runFullTrust
BoardScout is a desktop (.NET WinForms) application. It reads hardware and driver information through Windows
management interfaces and runs bundled read-only PowerShell inventory scripts.
