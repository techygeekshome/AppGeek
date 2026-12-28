$ErrorActionPreference = 'Stop'

# AppGeek ships an Inno Setup installer. The package downloads it from the GitHub release for the
# matching tag and verifies it against a SHA-256 checksum rather than embedding the binary. Because
# nothing is embedded, this package must NOT contain a tools\VERIFICATION.txt - that file is only
# for packages that ship a binary inside the nupkg, and including one is what the USP 8.0.0
# submission was rejected for.
$packageArgs = @{
  packageName    = 'appgeek'
  fileType       = 'exe'
  url            = 'https://github.com/techygeekshome/AppGeek/releases/download/v1.1.6/AppGeekSetup.exe'
  checksum       = '6a9e6dab337a68976abc314b1db76cc99c81430515bc544526e0f6171859a3fc'
  checksumType   = 'sha256'
  silentArgs     = '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP-'
  validExitCodes = @(0, 3010, 1641)
}

Install-ChocolateyPackage @packageArgs
