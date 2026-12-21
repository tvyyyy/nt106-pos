param([string]$BaseUrl = 'http://localhost:5227')
$ErrorActionPreference = 'Stop'
$available = (Invoke-RestMethod "$BaseUrl/api/products").data
foreach ($name in @('', 'Latte', 'Trà sữa matcha')) {
    $url = "$BaseUrl/api/recommendations/suggestions?topN=5"
    $id = $null
    if ($name) {
        $id = ($available | Where-Object productName -eq $name).productID
        if (!$id) { throw "Missing $name. Run --sync-catalog first." }
        $url += "&productId=$id"
    }
    $items = (Invoke-RestMethod $url).data
    if (!$items.Count -or $items.Count -gt 5) { throw "Unexpected size at $url" }
    $seen = @{}
    $previous = [double]::PositiveInfinity
    foreach ($item in $items) {
        $key = $item.productID
        if ($key -eq $id -or $seen.ContainsKey($key) -or $key -notin $available.productID -or
            $item.score -le 0 -or $item.score -gt $previous) { throw "Invalid suggestion at $url" }
        $seen[$key] = $true
        $previous = $item.score
    }
    Write-Output "$url -> $($items.name -join ', ')"
}
