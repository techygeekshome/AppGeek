$ErrorActionPreference = 'Stop'

# AppGeek ships an Inno Setup installer. The package downloads it from the GitHub release for the
# matching tag and verifies it against a SHA-256 checksum rather than embedding the binary. Because
# nothing is embedded, this package must NOT contain a tools\VERIFICATION.txt - that file is only
# for packages that ship a binary inside the nupkg, and including one is what the USP 8.0.0
# submission was rejected for.
$packageArgs = @{
  packageName    = 'appgeek'
  fileType       = 'exe'
  url            = 'https://github.com/techygeekshome/AppGeek/releases/download/v1.1.5/AppGeekSetup.exe'
  checksum       = '7d5096219795c8cae495cc64a1ab7835fd1c3372f2c113bb05caaa4e58b94c8a'
  checksumType   = 'sha256'
  silentArgs     = '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP-'
  validExitCodes = @(0, 3010, 1641)
}

Install-ChocolateyPackage @packageArgs
