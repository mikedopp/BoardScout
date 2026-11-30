# BoardScout privacy policy

Last updated: 2026-11-29

BoardScout reads information about your computer and the devices and network around it, and shows it to you.
It has no account, no advertising and no analytics, and the developer receives nothing from the app.

## What it reads and where it is kept
Hardware, drivers, storage, operating system and local network details, including the computer name, serial
numbers and local addresses. Scans, reports, settings and logs are stored only on your computer, in the app's own
data folder. Uninstalling the Store app removes that folder. Privacy mode masks identifying values in the window
and in exports.

## What goes online, and only when you ask
- **Check drivers / Download drivers:** contacts hardware vendor, PC maker and Microsoft catalog sites. Requests can
  include the model or hardware ID of the part being checked.
- **Look up my public IP:** one HTTPS request to Cloudflare (1.1.1.1).
- **Test my Internet speed:** exchanges test data with speed.cloudflare.com.
- **Machines:** connects over SSH to computers you choose and copies BoardScout to them. A missing build is
  downloaded from this project's GitHub releases when you click Get.
- **Links you click** open in your browser.

Those services see your IP address and handle requests under their own privacy policies.

The Connections page also talks to your local network (for example, it pings your router and can look for devices
on it) to draw and name it.

## Contact
Questions: https://github.com/mikedopp/BoardScout/issues
