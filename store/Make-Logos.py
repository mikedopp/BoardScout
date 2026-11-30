"""Renders the Store logos from the app icon with headless Edge (run only when the icon changes)."""
import pathlib, subprocess, tempfile
here = pathlib.Path(__file__).resolve().parent
svg = (here.parent / "src/BoardScout.App/Shell/icon.svg").read_text(encoding="utf-8")
edge = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
# name: (width, height, icon size)
logos = {"StoreLogo": (50, 50, 50), "Square44x44Logo": (44, 44, 44), "Square150x150Logo": (150, 150, 108),
         "Square44x44Logo.targetsize-256_altform-unplated": (256, 256, 256), "StoreIcon300": (300, 300, 300)}
with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as tmp:
    for name, (w, h, s) in logos.items():
        page = pathlib.Path(tmp) / "logo.html"
        # Edge windows have a minimum size, so draw at the top left of a larger page and crop.
        page.write_text(f"<html><body style='margin:0'>{svg.replace('<svg ', f'<svg width=\"{s}\" height=\"{s}\" style=\"position:absolute;left:{(w-s)//2}px;top:{(h-s)//2}px\" ', 1)}</body></html>", encoding="utf-8")
        big = pathlib.Path(tmp) / "shot.png"
        subprocess.run([edge, "--headless=new", "--disable-gpu", f"--user-data-dir={tmp}/profile", "--hide-scrollbars",
                        "--default-background-color=00000000", "--window-size=800,800", f"--screenshot={big}", page.as_uri()],
                       check=True, capture_output=True, timeout=90)
        ps = (f"Add-Type -AssemblyName System.Drawing; $a=[Drawing.Bitmap]::new('{big}'); "
              f"$b=$a.Clone([Drawing.Rectangle]::new(0,0,{w},{h}),$a.PixelFormat); $b.Save('{here / 'Assets' / (name + '.png')}'); $b.Dispose(); $a.Dispose()")
        subprocess.run(["pwsh", "-NoProfile", "-Command", ps], check=True)
        print(name, w, h)
