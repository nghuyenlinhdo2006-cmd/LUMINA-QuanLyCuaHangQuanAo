param([string]$In, [string]$Out)
# Chuyen noi dung markup (noidung.txt) thanh .docx, khong can Word/Python.
# Cu phap: # H1 | ## H2 | ### H3 | !! ghi chu vang | [[vang inline]] | - gach dau dong
# | a | b | = bang (dong dau la tieu de, o "#" cot dau = tu danh so) | @@code ... @@end | @@page | @@center x | @@title x | @@toc
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
function Esc([string]$s) { return [System.Security.SecurityElement]::Escape($s) }
function Runs([string]$text, [bool]$allYellow, [string]$extra) {
    $sb = New-Object System.Text.StringBuilder
    $parts = [regex]::Split($text, '(\[\[.*?\]\])')
    foreach ($p in $parts) {
        if ($p.Length -eq 0) { continue }
        $y = $allYellow; $t = $p
        if ($p.StartsWith('[[') -and $p.EndsWith(']]')) { $y = $true; $t = $p.Substring(2, $p.Length - 4) }
        $rpr = $extra
        if ($y) { $rpr += '<w:highlight w:val="yellow"/>' }
        [void]$sb.Append('<w:r><w:rPr>' + $rpr + '</w:rPr><w:t xml:space="preserve">' + (Esc $t) + '</w:t></w:r>')
    }
    return $sb.ToString()
}
function Para([string]$text, [string]$style, [string]$jc, [bool]$yellow, [string]$extra) {
    $ppr = ''
    if ($style) { $ppr += '<w:pStyle w:val="' + $style + '"/>' }
    if ($jc) { $ppr += '<w:jc w:val="' + $jc + '"/>' }
    return '<w:p><w:pPr>' + $ppr + '</w:pPr>' + (Runs $text $yellow $extra) + '</w:p>'
}
$lines = Get-Content -LiteralPath $In -Encoding UTF8
$body = New-Object System.Text.StringBuilder
$i = 0
while ($i -lt $lines.Count) {
    $l = $lines[$i]
    if ($l.Trim().Length -eq 0) { $i++; continue }
    if ($l.StartsWith('@@page')) { [void]$body.Append('<w:p><w:r><w:br w:type="page"/></w:r></w:p>'); $i++; continue }
    if ($l.StartsWith('@@toc')) {
        [void]$body.Append('<w:p><w:r><w:fldChar w:fldCharType="begin"/></w:r><w:r><w:instrText xml:space="preserve"> TOC \o "1-3" \h \z \u </w:instrText></w:r><w:r><w:fldChar w:fldCharType="separate"/></w:r><w:r><w:rPr><w:highlight w:val="yellow"/></w:rPr><w:t>Bam chuot phai vao day chon Update Field de tao muc luc tu dong.</w:t></w:r><w:r><w:fldChar w:fldCharType="end"/></w:r></w:p>')
        $i++; continue
    }
    if ($l.StartsWith('@@center ')) { [void]$body.Append((Para $l.Substring(9) '' 'center' $false '<w:b/>')); $i++; continue }
    if ($l.StartsWith('@@title ')) { [void]$body.Append((Para $l.Substring(8) '' 'center' $false '<w:b/><w:sz w:val="32"/>')); $i++; continue }
    if ($l.StartsWith('@@code')) {
        $i++
        while ($i -lt $lines.Count -and -not $lines[$i].StartsWith('@@end')) {
            [void]$body.Append((Para $lines[$i] 'Code' '' $false ''))
            $i++
        }
        $i++; continue
    }
    if ($l.StartsWith('|')) {
        $rows = @()
        while ($i -lt $lines.Count -and $lines[$i].StartsWith('|')) { $rows += $lines[$i]; $i++ }
        $tb = New-Object System.Text.StringBuilder
        [void]$tb.Append('<w:tbl><w:tblPr><w:tblW w:w="5000" w:type="pct"/><w:tblBorders>')
        foreach ($b in 'top','left','bottom','right','insideH','insideV') { [void]$tb.Append('<w:' + $b + ' w:val="single" w:sz="4" w:space="0" w:color="000000"/>') }
        [void]$tb.Append('</w:tblBorders></w:tblPr>')
        $n = 0
        for ($r = 0; $r -lt $rows.Count; $r++) {
            $cells = $rows[$r].Trim().Trim('|').Split('|')
            [void]$tb.Append('<w:tr>')
            if ($r -eq 0) { [void]$tb.Append('<w:trPr><w:tblHeader/></w:trPr>') }
            for ($c = 0; $c -lt $cells.Count; $c++) {
                $t = $cells[$c].Trim()
                if ($r -gt 0 -and $c -eq 0 -and $t -eq '#') { $n++; $t = [string]$n }
                $shade = ''
                $extra = ''
                if ($r -eq 0) { $shade = '<w:shd w:val="clear" w:color="auto" w:fill="D9E2F3"/>'; $extra = '<w:b/>' }
                [void]$tb.Append('<w:tc><w:tcPr>' + $shade + '</w:tcPr>' + (Para $t 'Cell' '' $false $extra) + '</w:tc>')
            }
            [void]$tb.Append('</w:tr>')
        }
        [void]$tb.Append('</w:tbl><w:p/>')
        [void]$body.Append($tb.ToString())
        continue
    }
    if ($l.StartsWith('### ')) { [void]$body.Append((Para $l.Substring(4) 'Heading3' '' $false '')); $i++; continue }
    if ($l.StartsWith('## ')) { [void]$body.Append((Para $l.Substring(3) 'Heading2' '' $false '')); $i++; continue }
    if ($l.StartsWith('# ')) { [void]$body.Append((Para $l.Substring(2) 'Heading1' '' $false '')); $i++; continue }
    if ($l.StartsWith('!! ')) { [void]$body.Append((Para ('[GHI CHU CHO NHOM] ' + $l.Substring(3)) '' '' $true '<w:i/>')); $i++; continue }
    if ($l.StartsWith('- ')) { [void]$body.Append((Para ([string][char]0x2022 + ' ' + $l.Substring(2)) 'Bullet' '' $false '')); $i++; continue }
    [void]$body.Append((Para $l '' 'both' $false ''))
    $i++
}
$ns = 'xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"'
$doc = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><w:document ' + $ns + '><w:body>' + $body.ToString() + '<w:sectPr><w:pgSz w:w="11906" w:h="16838"/><w:pgMar w:top="1134" w:right="1134" w:bottom="1134" w:left="1701" w:header="709" w:footer="709" w:gutter="0"/></w:sectPr></w:body></w:document>'
function HStyle($id, $name, $sz, $before) { return '<w:style w:type="paragraph" w:styleId="' + $id + '"><w:name w:val="' + $name + '"/><w:basedOn w:val="Normal"/><w:next w:val="Normal"/><w:qFormat/><w:pPr><w:keepNext/><w:spacing w:before="' + $before + '" w:after="120"/><w:outlineLvl w:val="' + ($id.Substring(7) - 1) + '"/></w:pPr><w:rPr><w:b/><w:sz w:val="' + $sz + '"/></w:rPr></w:style>' }
$styles = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><w:styles ' + $ns + '><w:docDefaults><w:rPrDefault><w:rPr><w:rFonts w:ascii="Times New Roman" w:hAnsi="Times New Roman" w:cs="Times New Roman" w:eastAsia="Times New Roman"/><w:sz w:val="26"/><w:lang w:val="vi-VN"/></w:rPr></w:rPrDefault><w:pPrDefault><w:pPr><w:spacing w:after="100" w:line="312" w:lineRule="auto"/></w:pPr></w:pPrDefault></w:docDefaults><w:style w:type="paragraph" w:default="1" w:styleId="Normal"><w:name w:val="Normal"/><w:qFormat/></w:style>' +
 (HStyle 'Heading1' 'heading 1' 32 360) + (HStyle 'Heading2' 'heading 2' 28 240) + (HStyle 'Heading3' 'heading 3' 26 200) +
 '<w:style w:type="paragraph" w:styleId="Bullet"><w:name w:val="Bullet"/><w:basedOn w:val="Normal"/><w:pPr><w:ind w:left="567" w:hanging="283"/></w:pPr></w:style>' +
 '<w:style w:type="paragraph" w:styleId="Cell"><w:name w:val="Cell"/><w:basedOn w:val="Normal"/><w:pPr><w:spacing w:before="40" w:after="40" w:line="240" w:lineRule="auto"/></w:pPr><w:rPr><w:sz w:val="22"/></w:rPr></w:style>' +
 '<w:style w:type="paragraph" w:styleId="Code"><w:name w:val="Code"/><w:basedOn w:val="Normal"/><w:pPr><w:shd w:val="clear" w:color="auto" w:fill="F2F2F2"/><w:spacing w:after="0" w:line="240" w:lineRule="auto"/></w:pPr><w:rPr><w:rFonts w:ascii="Consolas" w:hAnsi="Consolas" w:cs="Consolas"/><w:sz w:val="18"/></w:rPr></w:style></w:styles>'
$settings = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><w:settings ' + $ns + '><w:updateFields w:val="true"/></w:settings>'
$ct = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/><Override PartName="/word/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml"/><Override PartName="/word/settings.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.settings+xml"/></Types>'
$rels = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/></Relationships>'
$drels = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/><Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/settings" Target="settings.xml"/></Relationships>'
if (Test-Path $Out) { Remove-Item $Out -Force }
$zip = [System.IO.Compression.ZipFile]::Open($Out, 'Create')
$utf8 = New-Object System.Text.UTF8Encoding($false)
foreach ($e in @(@('[Content_Types].xml', $ct), @('_rels/.rels', $rels), @('word/document.xml', $doc), @('word/styles.xml', $styles), @('word/settings.xml', $settings), @('word/_rels/document.xml.rels', $drels))) {
    $entry = $zip.CreateEntry($e[0])
    $st = $entry.Open(); $bytes = $utf8.GetBytes($e[1]); $st.Write($bytes, 0, $bytes.Length); $st.Close()
}
$zip.Dispose()
Write-Output ('OK ' + $Out)
