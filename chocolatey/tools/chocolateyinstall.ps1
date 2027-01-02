$ErrorActionPreference = 'Stop'

# AppGeek ships an Inno Setup installer. The package downloads it from the GitHub release for the
# matching tag and verifies it against a SHA-256 checksum rather than embedding the binary. Because
# nothing is embedded, this package must NOT contain a tools\VERIFICATION.txt - that file is only
# for packages that ship a binary inside the nupkg, and including one is what the USP 8.0.0
# submission was rejected for.
$packageArgs = @{
  packageName    = 'appgeek'
  fileType       = 'exe'
  url            = 'https://github.com/techygeekshome/AppGeek/releases/download/v1.2.0/AppGeekSetup.exe'
  checksum       = '80077d8e9cbc650777a22a540398a86c280549d555acd3280fb9d0cebf2cc79f'
  checksumType   = 'sha256'
  silentArgs     = '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP-'
  validExitCodes = @(0, 3010, 1641)
}

Install-ChocolateyPackage @packageArgs
