param(
    [string]$ServerInstance = ".\SQLEXPRESS",
    [string]$DatabaseName = "InterRapidisimoLogisticaDb",
    [string]$Username = "",
    [string]$Password = ""
)

$ErrorActionPreference = "Stop"

function Build-ConnectionString([string]$db) {
    if ([string]::IsNullOrWhiteSpace($Username)) {
        return "Server=$ServerInstance;Database=$db;Integrated Security=True;TrustServerCertificate=True;"
    }
    return "Server=$ServerInstance;Database=$db;User Id=$Username;Password=$Password;TrustServerCertificate=True;"
}

function Invoke-SqlScriptFile([string]$connStr, [string]$filePath) {
    Write-Host "Ejecutando $(Split-Path $filePath -Leaf)..." -ForegroundColor Cyan
    $sql = Get-Content -Path $filePath -Raw -Encoding UTF8
    $batches = $sql -split '(?im)^\s*GO\s*$'
    $conn = New-Object System.Data.SqlClient.SqlConnection($connStr)
    $conn.Open()
    try {
        foreach ($batch in $batches) {
            if ([string]::IsNullOrWhiteSpace($batch)) { continue }
            $cmd = $conn.CreateCommand()
            $cmd.CommandText = $batch
            [void]$cmd.ExecuteNonQuery()
        }
    }
    finally {
        $conn.Close()
    }
}

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Invoke-SqlScriptFile (Build-ConnectionString "master")      (Join-Path $scriptDir "01_crear_base_de_datos.sql")
Invoke-SqlScriptFile (Build-ConnectionString $DatabaseName) (Join-Path $scriptDir "02_crear_esquema_y_secuencia.sql")
Invoke-SqlScriptFile (Build-ConnectionString $DatabaseName) (Join-Path $scriptDir "03_seed_idempotente.sql")

Write-Host "Base de datos [$DatabaseName] instalada y sembrada correctamente en [$ServerInstance]." -ForegroundColor Green
