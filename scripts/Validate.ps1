$names = @(Get-Content "$PSScriptRoot/../repositories.txt")
if (!$names.Count -or $names.Count -gt 99) { throw "Expected 1 to 99 titles" }
if ($names | Where-Object { $_ -notmatch '^[a-zA-Z0-9_.-]{1,100}$' }) { throw "Invalid title" }
if (($names | Sort-Object -Unique).Count -ne $names.Count) { throw "Duplicate repository" }
