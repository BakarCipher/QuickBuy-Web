param(
    [string]$Server = '.\SQLEXPRESS',
    [string]$Database = 'Test',
    [Parameter(Mandatory = $true)]
    [string]$Name,
    [Parameter(Mandatory = $true)]
    [string]$Email
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (-not ('PasswordStorage' -as [type])) {
    Add-Type -Path (Join-Path $root 'App_Code\DBHelper.cs'),
        (Join-Path $root 'App_Code\PasswordStorage.cs') `
        -ReferencedAssemblies 'System.Data.dll', 'System.Configuration.dll'
}

$password = Read-Host 'New local administrator password' -AsSecureString
$buffer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($password)
try {
    $plain = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($buffer).Trim()
    $validation = [DBHelper]::ValidatePassword($plain)
    if ($validation) { throw $validation }
    $verifier = [PasswordStorage]::Hash($plain)
}
finally {
    $plain = $null
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($buffer)
    $password.Dispose()
}

$Name = $Name.Trim()
$Email = $Email.Trim()
if (!$Name -or $Name.Length -gt 100 -or !$Email -or $Email.Length -gt 150) {
    throw 'Enter a name and email within the database field lengths.'
}

$settings = [System.Data.SqlClient.SqlConnectionStringBuilder]::new()
$settings['Data Source'] = $Server
$settings['Initial Catalog'] = $Database
$settings['Integrated Security'] = $true
$connection = [System.Data.SqlClient.SqlConnection]::new($settings.ConnectionString)
try {
    $connection.Open()
    $command = $connection.CreateCommand()
    try {
        $command.CommandText = 'INSERT INTO Admins (name, email, password) VALUES (@name, @email, @password)'
        $command.Parameters.Add('@name', [System.Data.SqlDbType]::NVarChar, 100).Value = $Name
        $command.Parameters.Add('@email', [System.Data.SqlDbType]::NVarChar, 150).Value = $Email
        $command.Parameters.Add('@password', [System.Data.SqlDbType]::NVarChar, 256).Value = $verifier
        [void]$command.ExecuteNonQuery()
    }
    finally {
        $command.Dispose()
    }
}
finally {
    $connection.Dispose()
}

Write-Output 'Local administrator created.'
