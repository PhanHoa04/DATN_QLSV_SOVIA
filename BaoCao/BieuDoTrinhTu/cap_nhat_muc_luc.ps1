param([string]$Docx, [string]$Pdf)
$w = New-Object -ComObject Word.Application
$w.Visible = $false
$w.DisplayAlerts = 0
try {
    $d = $w.Documents.Open($Docx, $false, $false, $false)
    "Mục lục (TOC): " + $d.TablesOfContents.Count + ", danh mục (TOF): " + $d.TablesOfFigures.Count
    $d.Fields.Update() | Out-Null
    for ($i = 1; $i -le $d.TablesOfContents.Count; $i++) { $d.TablesOfContents.Item($i).Update() }
    for ($i = 1; $i -le $d.TablesOfFigures.Count; $i++) { $d.TablesOfFigures.Item($i).Update() }
    $d.Repaginate()
    "Số trang: " + $d.ComputeStatistics(2)
    $d.Save()
    if ($Pdf) { $d.ExportAsFixedFormat($Pdf, 17); "Đã xuất PDF" }
    $d.Close($false)
} finally {
    $w.Quit()
}
