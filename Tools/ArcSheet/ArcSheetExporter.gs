/**
 * NTGH - Google Sheets to Unity Arc JSON Exporter + Drive Image Uploader
 *
 * Cách cài đặt trong Google Sheets:
 * 1. Mở Google Sheet -> Extensions -> Apps Script
 * 2. Dán toàn bộ file này vào và bấm Save (Ctrl+S)
 * 3. Tải lại trang Google Sheet -> xuất hiện menu "NTGH Arc Tools"
 *
 * Tính năng:
 * - Upload Image (NTGH_Images): Kéo-thả 1 hoặc nhiều ảnh -> lưu vào folder Google Drive "NTGH_Images"
 *   -> tự thêm/cập nhật dòng trong tab Catalog_Images kèm imageId, driveFileId và công thức =IMAGE(...)
 * - Sync Folder NTGH_Images: Quét toàn bộ ảnh có trong folder Drive "NTGH_Images" và đồng bộ vào Catalog_Images
 * - Export Arc JSON: Xuất JSON (tùy chọn nhúng Base64 ảnh từ Drive để Unity tự import thành Sprite)
 * - Validate Sheet: Kiểm tra lỗi cấu trúc trước khi xuất
 */

var DRIVE_IMAGE_FOLDER_NAME = 'NTGH_Images';

var VALID_TRIGGERS = {
  Start: true,
  PlayerHealth: true,
  EnemyHealth: true,
  End: true,
  TimeAfterFirstClick: true,
  Victory: true
};

function onOpen() {
  SpreadsheetApp.getUi()
    .createMenu('NTGH Arc Tools')
    .addItem('Upload Image (NTGH_Images)', 'showUploadImageDialog')
    .addItem('Sync Folder NTGH_Images', 'syncDriveFolderToCatalog')
    .addSeparator()
    .addItem('Export Arc JSON (nhanh, không kèm ảnh)', 'showExportJsonFastDialog')
    .addItem('Export Arc JSON (kèm ảnh từ Drive)', 'showExportJsonDialog')
    .addItem('Validate Sheet', 'validateSheetMenu')
    .addToUi();
}

// ============================================================================
// 1. UPLOAD IMAGE & SYNC GOOGLE DRIVE FOLDER (NTGH_Images)
// ============================================================================

function getOrCreateImageFolder() {
  var folders = DriveApp.getFoldersByName(DRIVE_IMAGE_FOLDER_NAME);
  if (folders.hasNext()) {
    return folders.next();
  }
  return DriveApp.createFolder(DRIVE_IMAGE_FOLDER_NAME);
}

function showUploadImageDialog() {
  var html = HtmlService.createHtmlOutput(
    '<!DOCTYPE html><html><head><meta charset="utf-8"><style>' +
    'body{font-family:Arial,sans-serif;margin:14px;color:#222;}' +
    '#drop{border:2px dashed #1a73e8;border-radius:10px;padding:28px 16px;text-align:center;background:#f4f8ff;cursor:pointer;transition:background .15s;}' +
    '#drop.over{background:#dceaff;}' +
    'input[type=text]{width:100%;padding:7px 9px;border:1px solid #ccc;border-radius:6px;box-sizing:border-box;margin-top:4px;}' +
    'label{font-size:12px;font-weight:bold;color:#444;display:block;margin-top:10px;}' +
    'button{margin-top:12px;padding:9px 16px;border:none;border-radius:6px;background:#1a73e8;color:#fff;font-weight:bold;cursor:pointer;width:100%;}' +
    'button:disabled{background:#9bbce8;cursor:not-allowed;}' +
    '#list{margin-top:10px;max-height:140px;overflow:auto;font-size:12px;color:#333;border:1px solid #eee;border-radius:6px;padding:6px;}' +
    '#log{margin-top:10px;font-size:12px;white-space:pre-wrap;color:#137333;}' +
    '.err{color:#c5221f !important;}' +
    '</style></head><body>' +
    '<div id="drop"><b>Kéo thả ảnh PNG/JPG vào đây</b><br><span style="font-size:12px;color:#555;">hoặc bấm để chọn 1 / nhiều file</span>' +
    '<input id="fileInput" type="file" accept="image/png,image/jpeg,image/webp" multiple style="display:none"></div>' +
    '<label>Tên nhân vật (tùy chọn - áp dụng cho các ảnh đang upload):</label>' +
    '<input id="charName" type="text" placeholder="Ví dụ: Đầu Bự, A Dũng...">' +
    '<label>Ghi chú (tùy chọn):</label>' +
    '<input id="note" type="text" placeholder="Ví dụ: Biểu cảm tức giận">' +
    '<div id="list">Chưa chọn file nào.</div>' +
    '<button id="btnUpload" disabled onclick="startUpload()">Upload vào Drive (' + DRIVE_IMAGE_FOLDER_NAME + ') & Thêm vào Catalog_Images</button>' +
    '<div id="log"></div>' +
    '<script>' +
    'var selectedFiles=[];' +
    'var drop=document.getElementById("drop");' +
    'var inp=document.getElementById("fileInput");' +
    'var list=document.getElementById("list");' +
    'var btn=document.getElementById("btnUpload");' +
    'var log=document.getElementById("log");' +
    'drop.onclick=function(){inp.click();};' +
    'drop.ondragover=function(e){e.preventDefault();drop.classList.add("over");};' +
    'drop.ondragleave=function(){drop.classList.remove("over");};' +
    'drop.ondrop=function(e){e.preventDefault();drop.classList.remove("over");handleFiles(e.dataTransfer.files);};' +
    'inp.onchange=function(e){handleFiles(e.target.files);};' +
    'function handleFiles(files){' +
    '  selectedFiles=Array.from(files||[]);' +
    '  if(!selectedFiles.length){list.textContent="Chưa chọn file nào.";btn.disabled=true;return;}' +
    '  list.innerHTML=selectedFiles.map(function(f){return "• "+f.name+" ("+Math.round(f.size/1024)+" KB)";}).join("<br>");' +
    '  btn.disabled=false;log.textContent="";log.className="";' +
    '}' +
    'function readAsBase64(file){return new Promise(function(res,rej){var r=new FileReader();r.onload=function(){var s=r.result||"";res(s.substring(s.indexOf(",")+1));};r.onerror=rej;r.readAsDataURL(file);});}' +
    'async function startUpload(){' +
    '  btn.disabled=true;log.className="";log.textContent="Đang upload "+selectedFiles.length+" ảnh...";' +
    '  var charName=document.getElementById("charName").value.trim();' +
    '  var note=document.getElementById("note").value.trim();' +
    '  var done=0, msgs=[];' +
    '  for(var i=0;i<selectedFiles.length;i++){' +
    '    var f=selectedFiles[i];' +
    '    try{' +
    '      var b64=await readAsBase64(f);' +
    '      var res=await new Promise(function(resolve,reject){' +
    '        google.script.run.withSuccessHandler(resolve).withFailureHandler(reject).uploadImageToDrive({fileName:f.name,mimeType:f.type||"image/png",base64:b64,characterName:charName,note:note});' +
    '      });' +
    '      done++;msgs.push("✓ "+res.imageId+" ("+res.action+")");' +
    '      log.textContent="Đã xong "+done+"/"+selectedFiles.length+":\\n"+msgs.join("\\n");' +
    '    }catch(err){' +
    '      log.className="err";msgs.push("✗ "+f.name+": "+(err&&err.message?err.message:err));' +
    '      log.textContent=msgs.join("\\n");' +
    '    }' +
    '  }' +
    '  btn.disabled=false;' +
    '}' +
    '</script></body></html>'
  ).setWidth(480).setHeight(470);

  SpreadsheetApp.getUi().showModalDialog(html, 'Upload Image → Drive (' + DRIVE_IMAGE_FOLDER_NAME + ')');
}

function uploadImageToDrive(payload) {
  if (!payload || !payload.fileName || !payload.base64) {
    throw new Error('Thiếu dữ liệu file ảnh.');
  }

  var folder = getOrCreateImageFolder();
  var bytes = Utilities.base64Decode(payload.base64);
  var mimeType = payload.mimeType || 'image/png';
  var fileName = String(payload.fileName).trim();
  var imageId = stripExtension(fileName);

  // Replace existing file with the same name in NTGH_Images if present
  var existing = folder.getFilesByName(fileName);
  while (existing.hasNext()) {
    existing.next().setTrashed(true);
  }

  var blob = Utilities.newBlob(bytes, mimeType, fileName);
  var file = folder.createFile(blob);
  file.setSharing(DriveApp.Access.ANYONE_WITH_LINK, DriveApp.Permission.VIEW);
  var fileId = file.getId();

  var action = upsertCatalogImageRow(imageId, fileId, payload.characterName || '', payload.note || '');
  return { imageId: imageId, driveFileId: fileId, action: action };
}

function syncDriveFolderToCatalog() {
  var folder = getOrCreateImageFolder();
  var files = folder.getFiles();
  var added = 0;
  var updated = 0;

  while (files.hasNext()) {
    var file = files.next();
    var mime = file.getMimeType() || '';
    if (mime.indexOf('image/') !== 0) continue;

    file.setSharing(DriveApp.Access.ANYONE_WITH_LINK, DriveApp.Permission.VIEW);
    var imageId = stripExtension(file.getName());
    var action = upsertCatalogImageRow(imageId, file.getId(), '', '');
    if (action === 'added') added++;
    else if (action === 'updated') updated++;
  }

  SpreadsheetApp.getUi().alert(
    'Sync hoàn tất!',
    'Folder Drive: ' + DRIVE_IMAGE_FOLDER_NAME +
    '\n- Thêm mới: ' + added +
    '\n- Cập nhật driveFileId: ' + updated,
    SpreadsheetApp.getUi().ButtonSet.OK
  );
}

function upsertCatalogImageRow(imageId, driveFileId, characterName, note) {
  var ss = SpreadsheetApp.getActiveSpreadsheet();
  var sheet = ss.getSheetByName('Catalog_Images');
  if (!sheet) {
    throw new Error('Không tìm thấy tab "Catalog_Images".');
  }

  var lastRow = sheet.getLastRow();
  var values = lastRow >= 2 ? sheet.getRange(2, 1, lastRow - 1, 5).getValues() : [];

  for (var i = 0; i < values.length; i++) {
    if (str(values[i][0]).toLowerCase() === imageId.toLowerCase()) {
      var rowNum = i + 2;
      sheet.getRange(rowNum, 2).setFormula(buildPreviewFormula(rowNum));
      sheet.getRange(rowNum, 3).setValue(driveFileId);
      if (characterName) sheet.getRange(rowNum, 4).setValue(characterName);
      if (note) sheet.getRange(rowNum, 5).setValue(note);
      sheet.setRowHeight(rowNum, 64);
      return 'updated';
    }
  }

  var newRow = Math.max(2, lastRow + 1);
  sheet.getRange(newRow, 1).setValue(imageId);
  sheet.getRange(newRow, 2).setFormula(buildPreviewFormula(newRow));
  sheet.getRange(newRow, 3).setValue(driveFileId);
  sheet.getRange(newRow, 4).setValue(characterName || '');
  sheet.getRange(newRow, 5).setValue(note || '');
  sheet.setRowHeight(newRow, 64);
  return 'added';
}

function buildPreviewFormula(rowNum) {
  return '=IF(C' + rowNum + '="","",IMAGE("https://drive.google.com/thumbnail?id="&C' + rowNum + '&"&sz=w256"))';
}

function stripExtension(fileName) {
  var idx = fileName.lastIndexOf('.');
  return idx > 0 ? fileName.substring(0, idx) : fileName;
}

// ============================================================================
// 2. VALIDATE & EXPORT ARC JSON (WITH OPTIONAL DRIVE BASE64 IMAGES)
// ============================================================================

function validateSheetMenu() {
  var result = buildArcJsonFromSheet(false);
  var ui = SpreadsheetApp.getUi();
  if (result.errors.length === 0 && result.warnings.length === 0) {
    ui.alert(
      'Validate thành công!',
      'Arc: ' + result.data.arcName +
      '\nSố Level: ' + result.data.levels.length +
      '\nTổng số dòng thoại: ' + result.totalLines +
      '\nẢnh có driveFileId: ' + result.driveImageCount +
      '\nKhông có lỗi hay cảnh báo.',
      ui.ButtonSet.OK
    );
    return;
  }

  var msg = '';
  if (result.errors.length > 0) {
    msg += 'LỖI (' + result.errors.length + '):\n- ' + result.errors.slice(0, 15).join('\n- ') + '\n\n';
  }
  if (result.warnings.length > 0) {
    msg += 'CẢNH BÁO (' + result.warnings.length + '):\n- ' + result.warnings.slice(0, 15).join('\n- ');
  }
  ui.alert('Kết quả Validate', msg, ui.ButtonSet.OK);
}

// Fast path: no Drive downloads. Use when every image already exists in Unity
// (the importer keeps existing sprites by default anyway).
function showExportJsonFastDialog() {
  showExportJsonDialogInternal(false);
}

// Embeds base64 only for images that the arc actually references.
function showExportJsonDialog() {
  showExportJsonDialogInternal(true);
}

// Above this size the dialog shows only a preview: rendering MBs of text in a textarea is very slow.
var EXPORT_PREVIEW_MAX_CHARS = 200000;

function showExportJsonDialogInternal(embedDriveImages) {
  var result = buildArcJsonFromSheet(embedDriveImages);
  var jsonText = JSON.stringify(result.data, null, 2);
  var fileName = 'Arc_' + (result.data.arcId || 'Export') + '.json';
  var isLarge = jsonText.length > EXPORT_PREVIEW_MAX_CHARS;
  // Pass the JSON as UTF-8 base64 so no HTML escaping of the full text is needed.
  var jsonB64 = Utilities.base64Encode(jsonText, Utilities.Charset.UTF_8);
  var sizeKb = Math.round(jsonText.length / 1024);

  var warningsHtml = '';
  if (result.errors.length > 0) {
    warningsHtml += '<div style="background:#ffe5e5;color:#900;padding:8px;border-radius:6px;margin-bottom:8px;font-size:12px;">' +
      '<b>Lỗi (' + result.errors.length + '):</b><br>' +
      result.errors.slice(0, 10).map(escapeHtml).join('<br>') + '</div>';
  }
  if (result.warnings.length > 0) {
    warningsHtml += '<div style="background:#fff6d6;color:#7a5800;padding:8px;border-radius:6px;margin-bottom:8px;font-size:12px;">' +
      '<b>Cảnh báo (' + result.warnings.length + '):</b><br>' +
      result.warnings.slice(0, 10).map(escapeHtml).join('<br>') + '</div>';
  }

  var html = HtmlService.createHtmlOutput(
    '<!DOCTYPE html><html><head><meta charset="utf-8"><style>' +
    'body{font-family:Arial,sans-serif;margin:12px;color:#222;}' +
    '.bar{display:flex;gap:8px;margin-bottom:10px;align-items:center;}' +
    'button{padding:8px 14px;border:none;border-radius:6px;cursor:pointer;font-weight:bold;}' +
    '.primary{background:#1a73e8;color:#fff;}' +
    '.secondary{background:#e8eaed;color:#222;}' +
    'textarea{width:100%;height:380px;font-family:Consolas,monospace;font-size:12px;box-sizing:border-box;padding:8px;border:1px solid #ccc;border-radius:6px;}' +
    '.meta{font-size:12px;color:#555;margin-left:auto;}' +
    '</style></head><body>' +
    warningsHtml +
    '<div class="bar">' +
    '<button class="primary" onclick="downloadJson()">Tải file ' + escapeHtml(fileName) + '</button>' +
    '<button class="secondary" onclick="copyJson()">Copy JSON</button>' +
    '<span class="meta" id="status">Levels: ' + result.data.levels.length + ' | Lines: ' + result.totalLines +
    ' | Ảnh nhúng: ' + result.embeddedImageCount + ' | ' + sizeKb + ' KB</span>' +
    '</div>' +
    (isLarge ? '<div style="font-size:12px;color:#555;margin-bottom:6px;">File lớn: chỉ hiển thị phần đầu, nhưng "Copy JSON" và "Tải file" vẫn lấy JSON đầy đủ.</div>' : '') +
    '<textarea id="jsonOut" readonly></textarea>' +
    '<script>' +
    'var JSON_B64=' + JSON.stringify(jsonB64) + ';' +
    'var IS_LARGE=' + (isLarge ? 'true' : 'false') + ';' +
    'var PREVIEW_MAX=' + EXPORT_PREVIEW_MAX_CHARS + ';' +
    'var jsonText=(function(){var bin=atob(JSON_B64);var bytes=new Uint8Array(bin.length);for(var i=0;i<bin.length;i++)bytes[i]=bin.charCodeAt(i);return new TextDecoder("utf-8").decode(bytes);})();' +
    'document.getElementById("jsonOut").value=IS_LARGE?jsonText.substring(0,PREVIEW_MAX)+"\\n...":jsonText;' +
    // Always copies the FULL JSON (the textarea may only hold a preview). Then paste it in Unity's importer.
    'function setStatus(m){document.getElementById("status").textContent=m;}' +
    'function copyFallback(){var t=document.createElement("textarea");t.value=jsonText;t.style.position="fixed";t.style.opacity="0";document.body.appendChild(t);t.select();var ok=false;try{ok=document.execCommand("copy");}catch(e){}document.body.removeChild(t);setStatus(ok?"Đã copy JSON! Sang Unity bấm \\"Dán JSON từ clipboard\\".":"Không copy được, hãy dùng Tải file.");}' +
    'function copyJson(){if(navigator.clipboard&&navigator.clipboard.writeText){navigator.clipboard.writeText(jsonText).then(function(){setStatus("Đã copy JSON! Sang Unity bấm \\"Dán JSON từ clipboard\\".");},copyFallback);}else{copyFallback();}}' +
    'function downloadJson(){var blob=new Blob([jsonText],{type:"application/json;charset=utf-8"});var url=URL.createObjectURL(blob);var a=document.createElement("a");a.href=url;a.download=' + JSON.stringify(fileName) + ';document.body.appendChild(a);a.click();document.body.removeChild(a);URL.revokeObjectURL(url);document.getElementById("status").textContent="Đã tải file!";}' +
    '</script></body></html>'
  ).setWidth(760).setHeight(540);

  SpreadsheetApp.getUi().showModalDialog(html, 'Export Arc JSON — ' + (result.data.arcName || result.data.arcId));
}

function buildArcJsonFromSheet(embedDriveImages) {
  var ss = SpreadsheetApp.getActiveSpreadsheet();
  var errors = [];
  var warnings = [];

  // 1. ArcInfo
  var arcInfoSheet = ss.getSheetByName('ArcInfo');
  if (!arcInfoSheet) {
    throw new Error('Không tìm thấy sheet "ArcInfo".');
  }
  var arcInfo = {};
  var arcRows = arcInfoSheet.getDataRange().getValues();
  for (var i = 1; i < arcRows.length; i++) {
    var key = str(arcRows[i][0]);
    if (!key) continue;
    arcInfo[key] = str(arcRows[i][1]);
  }

  // 2. Catalog_Images (A: imageId, B: preview, C: driveFileId, D: characterName, E: note)
  var imageCatalog = [];
  var imageMap = {};
  var driveImageCount = 0;
  var embeddedImageCount = 0;
  var imgSheet = ss.getSheetByName('Catalog_Images');
  if (imgSheet) {
    var imgRows = imgSheet.getDataRange().getValues();
    for (var r = 1; r < imgRows.length; r++) {
      var imageId = str(imgRows[r][0]);
      if (!imageId) continue;
      if (imageMap[imageId]) {
        warnings.push('Catalog_Images dòng ' + (r + 1) + ': Trùng imageId "' + imageId + '".');
        continue;
      }
      var driveFileId = str(imgRows[r][2]);
      var entry = {
        imageId: imageId,
        driveFileId: driveFileId,
        fileExt: 'png',
        imageBase64: ''
      };

      if (driveFileId) {
        driveImageCount++;
      }
      // Drive downloads happen at the end, only for images the arc references.
      entry._rowNum = r + 1;

      imageMap[imageId] = entry;
      imageCatalog.push(entry);
    }
  } else {
    warnings.push('Không tìm thấy sheet "Catalog_Images".');
  }

  // 2b. Characters (optional sheet: A:characterId | B:name | C:imageId | D:imagePreview | E:health | F:attack | G:defence | H:isPlayer | I:equippedWeaponId | J:equippedOutfitId | K:rewardCardId | L:note | M:equippedCardIds(ignored) | N:linkedCardId | O:attackInterval | P..AI:card*)
  var characters = [];
  var charById = {};
  var charSheet = ss.getSheetByName('Characters');
  if (charSheet) {
    var charRows = charSheet.getDataRange().getValues();
    var hdr = charRows.length > 0 ? charRows[0] : [];
    // Enemy support cards are set per level (Levels column enemyCardIds); a Characters equippedCardIds column is ignored.
    // Optional columns (looked up by header name):
    var linkedColIdx = findHeaderIndex(hdr, 'linkedcardid');
    var atkIntColIdx = findHeaderIndex(hdr, 'attackinterval');
    var cardIdColIdx = findHeaderIndex(hdr, 'cardid');
    var cardDisplayNameColIdx = findHeaderIndex(hdr, 'carddisplayname');
    var cardRoleColIdx = findHeaderIndex(hdr, 'cardrole');
    var cardTypeColIdx = findHeaderIndex(hdr, 'cardtype');
    var cardEffColIdx = findHeaderIndex(hdr, 'cardeffectvalue');
    var cardEffMaxColIdx = findHeaderIndex(hdr, 'cardeffectvaluemax');
    var cardHealIntColIdx = findHeaderIndex(hdr, 'cardhealintervalseconds');
    var cardDefColIdx = findHeaderIndex(hdr, 'carddefense');
    var cardUnlockSrcColIdx = findHeaderIndex(hdr, 'cardunlocksource');
    var cardUnlockMthColIdx = findHeaderIndex(hdr, 'cardunlockmethod');
    var cardPriceColIdx = findHeaderIndex(hdr, 'cardpricegold');
    var cardAdsColIdx = findHeaderIndex(hdr, 'cardadsrequired');
    var cardDefUnlockColIdx = findHeaderIndex(hdr, 'cardunlockedbydefault');
    var cardMainHeroColIdx = findHeaderIndex(hdr, 'cardismainhero');
    var cardUnlockWithColIdx = findHeaderIndex(hdr, 'cardunlockwithids');
    var cardTitleColIdx = findHeaderIndex(hdr, 'cardtitle');
    var cardFactionColIdx = findHeaderIndex(hdr, 'cardfaction');
    var cardDescColIdx = findHeaderIndex(hdr, 'carddescription');
    var cardDetailColIdx = findHeaderIndex(hdr, 'carddetail');
    var cardSkillDetailColIdx = findHeaderIndex(hdr, 'cardskilldetail');
    var bangHoiColIdx = findHeaderIndex(hdr, 'banghoi');
    var chucVuColIdx = findHeaderIndex(hdr, 'chucvu');

    for (var cr = 1; cr < charRows.length; cr++) {
      var cId = str(charRows[cr][0]);
      if (!cId) continue;
      if (charById[cId]) {
        warnings.push('Characters dòng ' + (cr + 1) + ': Trùng characterId "' + cId + '".');
        continue;
      }
      var cRow = charRows[cr];
      var cardIdVal = cardIdColIdx >= 0 ? str(cRow[cardIdColIdx]) : '';
      var charObj = {
        characterId: cId,
        name: str(cRow[1]) || cId,
        imageId: str(cRow[2]),
        health: toInt(cRow[4], 100),
        attack: toInt(cRow[5], 5),
        defence: toInt(cRow[6], 5),
        isPlayer: toBool(cRow[7]),
        equippedWeaponId: str(cRow[8]),
        equippedOutfitId: str(cRow[9]),
        rewardCardId: str(cRow[10]),
        linkedCardId: linkedColIdx >= 0 ? str(cRow[linkedColIdx]) : '',
        hasAttackInterval: atkIntColIdx >= 0,
        attackInterval: atkIntColIdx >= 0 ? Math.max(0, toFloat(cRow[atkIntColIdx], 0)) : 0,
        hasCardFields: cardIdColIdx >= 0,
        cardId: cardIdVal,
        cardDisplayName: cardDisplayNameColIdx >= 0 ? str(cRow[cardDisplayNameColIdx]) : '',
        cardRole: cardRoleColIdx >= 0 ? str(cRow[cardRoleColIdx]) : '',
        cardType: cardTypeColIdx >= 0 ? str(cRow[cardTypeColIdx]) : '',
        cardEffectValue: cardEffColIdx >= 0 ? toInt(cRow[cardEffColIdx], 0) : 0,
        cardEffectValueMax: cardEffMaxColIdx >= 0 ? toInt(cRow[cardEffMaxColIdx], 0) : 0,
        cardHealIntervalSeconds: cardHealIntColIdx >= 0 ? toFloat(cRow[cardHealIntColIdx], 5) : 5,
        cardDefense: cardDefColIdx >= 0 ? toInt(cRow[cardDefColIdx], 0) : 0,
        cardUnlockSource: cardUnlockSrcColIdx >= 0 ? str(cRow[cardUnlockSrcColIdx]) : '',
        cardUnlockMethod: cardUnlockMthColIdx >= 0 ? str(cRow[cardUnlockMthColIdx]) : '',
        cardPriceGold: cardPriceColIdx >= 0 ? toInt(cRow[cardPriceColIdx], 300) : 300,
        cardAdsRequired: cardAdsColIdx >= 0 ? toInt(cRow[cardAdsColIdx], 1) : 1,
        cardUnlockedByDefault: cardDefUnlockColIdx >= 0 ? toBool(cRow[cardDefUnlockColIdx]) : false,
        cardIsMainHero: cardMainHeroColIdx >= 0 ? toBool(cRow[cardMainHeroColIdx]) : false,
        cardUnlockWithIds: cardUnlockWithColIdx >= 0 ? splitList(cRow[cardUnlockWithColIdx]) : [],
        cardTitle: cardTitleColIdx >= 0 ? str(cRow[cardTitleColIdx]) : '',
        cardFaction: cardFactionColIdx >= 0 ? str(cRow[cardFactionColIdx]) : '',
        cardDescription: cardDescColIdx >= 0 ? str(cRow[cardDescColIdx]) : '',
        cardDetail: cardDetailColIdx >= 0 ? str(cRow[cardDetailColIdx]) : '',
        cardSkillDetail: cardSkillDetailColIdx >= 0 ? str(cRow[cardSkillDetailColIdx]) : '',
        hasBangHoiChucVu: bangHoiColIdx >= 0 || chucVuColIdx >= 0,
        bangHoi: bangHoiColIdx >= 0 ? str(cRow[bangHoiColIdx]) : '',
        chucVu: chucVuColIdx >= 0 ? str(cRow[chucVuColIdx]) : ''
      };
      characters.push(charObj);
      charById[cId] = charObj;
    }
  }

  for (var ec = 0; ec < characters.length; ec++) {
    characters[ec].linkedCardId = mapCharacterToCardId(charById, characters[ec].linkedCardId) || characters[ec].rewardCardId;
  }

  // 3. Levels
  var levelsSheet = ss.getSheetByName('Levels');
  if (!levelsSheet) {
    throw new Error('Không tìm thấy sheet "Levels".');
  }
  var levelRows = levelsSheet.getDataRange().getValues();
  // Optional column (by header name): lockedCardIds = cards the player cannot bring into this level
  // (character absent per story). Cards on the enemy side are blocked automatically.
  var lockedColIdx = levelRows.length > 0 ? findHeaderIndex(levelRows[0], 'lockedcardids') : -1;
  // Optional column (by header name): enemyCardIds = the enemy's support cards in this level (max 3, empty = none).
  // Without the column, hasEnemyCardIds stays false and the importer keeps the cards already on LevelData.
  var enemyCardsColIdx = levelRows.length > 0 ? findHeaderIndex(levelRows[0], 'enemycardids') : -1;
  // Optional columns (by header name): stageBackground (file name without extension) and stageGroundY (0..1, default 0.15).
  var stageBgColIdx = levelRows.length > 0 ? findHeaderIndex(levelRows[0], 'stagebackground') : -1;
  var stageGroundColIdx = levelRows.length > 0 ? findHeaderIndex(levelRows[0], 'stagegroundy') : -1;
  var levels = [];
  var levelById = {};
  var defaultPlayerFallback = arcInfo.defaultPlayerId || '';

  for (var l = 1; l < levelRows.length; l++) {
    var levelId = str(levelRows[l][0]);
    if (!levelId) continue;
    if (levelById[levelId]) {
      errors.push('Levels dòng ' + (l + 1) + ': Trùng levelId "' + levelId + '".');
      continue;
    }
    var levelObj = {
      levelId: levelId,
      levelOrder: toInt(levelRows[l][1], levels.length + 1),
      displayName: str(levelRows[l][2]),
      defaultPlayerId: str(levelRows[l][3]) || defaultPlayerFallback,
      enemyId: str(levelRows[l][4]),
      finalStandEnemyHealth: clamp01(toFloat(levelRows[l][5], 0)),
      itemRewardId: str(levelRows[l][6]),
      videoClipName: str(levelRows[l][7]),
      textJsonName: str(levelRows[l][8]),
      lockedCardIds: lockedColIdx >= 0
        ? splitList(levelRows[l][lockedColIdx]).map(function (id) { return mapCharacterToCardId(charById, id); })
        : [],
      hasEnemyCardIds: enemyCardsColIdx >= 0,
      enemyCardIds: enemyCardsColIdx >= 0
        ? splitList(levelRows[l][enemyCardsColIdx]).map(function (id) { return mapCharacterToCardId(charById, id); })
        : [],
      stageBackground: stageBgColIdx >= 0 ? str(levelRows[l][stageBgColIdx]) : '',
      stageGroundY: stageGroundColIdx >= 0 ? clamp01(toFloat(levelRows[l][stageGroundColIdx], 0.15)) : 0.15,
      conversations: []
    };
    if (levelObj.enemyCardIds.length > 3) {
      warnings.push('Levels dòng ' + (l + 1) + ': enemyCardIds có ' + levelObj.enemyCardIds.length + ' thẻ, chỉ 3 thẻ đầu được dùng.');
    }
    levels.push(levelObj);
    levelById[levelId] = levelObj;
  }

  levels.sort(function (a, b) { return a.levelOrder - b.levelOrder; });

  // 4. Dialogues
  // Header: A:levelId | B:groupId | C:trigger | D:healthThreshold | E:delaySeconds |
  //         F:lineOrder | G:isPlayer | H:imageId | I:imagePreview | J:speaker | K:content |
  //         L:rewardCard1 | M:rewardCard2 | N:rewardCard3 | O:stageDirection |
  //         P:defaultPlayer | Q:enemy | R:videoClipName | S:enlargeImage (optional, looked up by header name)
  var dlgSheet = ss.getSheetByName('Dialogues');
  if (!dlgSheet) {
    throw new Error('Không tìm thấy sheet "Dialogues".');
  }
  var dlgRows = dlgSheet.getDataRange().getValues();
  // Detect whether column I is imagePreview (new layout) or speaker (legacy layout)
  var hasPreviewCol = dlgRows.length > 0 && str(dlgRows[0][8]).toLowerCase() === 'imagepreview';
  var colOffset = hasPreviewCol ? 1 : 0;
  // Optional column (by header name): videoClipName -> ConversationData.videoClip (inline cutscene)
  var videoColIdx = dlgRows.length > 0 ? findHeaderIndex(dlgRows[0], 'videoclipname') : -1;
  // Optional column (by header name): enlargeImage -> ConversationData.enlargeImage (2x centered portrait)
  var enlargeColIdx = dlgRows.length > 0 ? findHeaderIndex(dlgRows[0], 'enlargeimage') : -1;

  var groupIndexMap = {};
  var totalLines = 0;

  for (var d = 1; d < dlgRows.length; d++) {
    var row = dlgRows[d];
    var rowNum = d + 1;
    var lvId = str(row[0]);
    var groupId = str(row[1]);
    var trigger = str(row[2]);
    var healthThreshold = toFloat(row[3], 0);
    var delaySeconds = toFloat(row[4], 0);
    var lineOrder = toInt(row[5], 0);
    var isPlayer = toBool(row[6]);
    var imgId = str(row[7]);
    var speaker = str(row[8 + colOffset]);
    var content = str(row[9 + colOffset]);
    var card1 = str(row[10 + colOffset]);
    var card2 = str(row[11 + colOffset]);
    var card3 = str(row[12 + colOffset]);
    var dlgDefaultPlayer = str(row[14 + colOffset]);
    var dlgEnemy = str(row[15 + colOffset]);
    var lineVideo = videoColIdx >= 0 ? str(row[videoColIdx]) : '';
    var enlargeImage = enlargeColIdx >= 0 ? toBool(row[enlargeColIdx]) : false;

    if (!lvId && !content && !imgId && !lineVideo) continue;

    var targetLevel = levelById[lvId];
    if (!targetLevel) {
      errors.push('Dialogues dòng ' + rowNum + ': levelId "' + lvId + '" không có trong sheet Levels.');
      continue;
    }

    if (dlgDefaultPlayer) targetLevel.defaultPlayerId = dlgDefaultPlayer;
    if (dlgEnemy) targetLevel.enemyId = dlgEnemy;

    if (!groupId) {
      groupId = 'G_ROW_' + rowNum;
      warnings.push('Dialogues dòng ' + rowNum + ': Thiếu groupId, tự gán "' + groupId + '".');
    }

    if (!VALID_TRIGGERS[trigger]) {
      errors.push('Dialogues dòng ' + rowNum + ': Trigger "' + trigger + '" không hợp lệ.');
      trigger = 'Start';
    }

    if ((trigger === 'PlayerHealth' || trigger === 'EnemyHealth') && (healthThreshold <= 0 || healthThreshold > 1)) {
      warnings.push('Dialogues dòng ' + rowNum + ': Trigger ' + trigger + ' nên có healthThreshold trong khoảng (0, 1].');
    }

    if (trigger === 'TimeAfterFirstClick' && delaySeconds < 0) {
      errors.push('Dialogues dòng ' + rowNum + ': delaySeconds không được âm.');
      delaySeconds = 0;
    }

    if (imgId && !(imgId in imageMap)) {
      warnings.push('Dialogues dòng ' + rowNum + ': imageId "' + imgId + '" chưa có trong Catalog_Images.');
    }

    var groupKey = lvId + '||' + groupId;
    var conv = groupIndexMap[groupKey];
    if (!conv) {
      conv = {
        groupId: groupId,
        trigger: trigger,
        healthThreshold: (trigger === 'PlayerHealth' || trigger === 'EnemyHealth') ? clamp01(healthThreshold) : 0,
        delaySeconds: (trigger === 'TimeAfterFirstClick') ? Math.max(0, delaySeconds) : 0,
        lines: []
      };
      groupIndexMap[groupKey] = conv;
      targetLevel.conversations.push(conv);
    }

    var rewardCardIds = [];
    var rawCards = [card1, card2, card3];
    for (var rc = 0; rc < rawCards.length; rc++) {
      var rawId = rawCards[rc];
      if (!rawId) continue;
      var mapped = (charById[rawId] && charById[rawId].rewardCardId) ? charById[rawId].rewardCardId : rawId;
      rewardCardIds.push(mapped);
    }

    conv.lines.push({
      lineOrder: lineOrder > 0 ? lineOrder : (conv.lines.length + 1),
      isPlayer: isPlayer,
      imageId: imgId,
      speaker: speaker,
      content: content,
      videoClipName: lineVideo,
      enlargeImage: enlargeImage,
      rewardCardIds: rewardCardIds
    });
    totalLines++;
  }

  for (var li = 0; li < levels.length; li++) {
    var convs = levels[li].conversations;
    for (var ci = 0; ci < convs.length; ci++) {
      convs[ci].lines.sort(function (a, b) { return a.lineOrder - b.lineOrder; });
    }
  }

  if (embedDriveImages) {
    embeddedImageCount = embedReferencedImages(imageMap, characters, levels, warnings);
  }
  for (var ic = 0; ic < imageCatalog.length; ic++) {
    delete imageCatalog[ic]._rowNum;
  }

  var payload = {
    schemaVersion: toInt(arcInfo.schemaVersion, 1),
    arcId: arcInfo.arcId || 'NewArc',
    arcName: arcInfo.arcName || arcInfo.arcId || 'New Arc',
    outputFolder: arcInfo.outputFolder || ('Assets/Project/Scenes/Data/' + (arcInfo.arcId || 'NewArc')),
    arcsDataPath: arcInfo.arcsDataPath || 'Assets/Project/Scenes/Data/ArcsData.asset',
    defaultPlayerId: defaultPlayerFallback,
    imageCatalog: imageCatalog,
    characters: characters,
    levels: levels
  };

  return {
    data: payload,
    errors: errors,
    warnings: warnings,
    totalLines: totalLines,
    driveImageCount: driveImageCount,
    embeddedImageCount: embeddedImageCount
  };
}

// Downloads base64 only for catalog images used by a character portrait or a dialogue line.
// Each image is fetched once even if many lines use it. Returns the number embedded.
function embedReferencedImages(imageMap, characters, levels, warnings) {
  var used = {};
  for (var c = 0; c < characters.length; c++) {
    if (characters[c].imageId) used[characters[c].imageId] = true;
  }
  for (var l = 0; l < levels.length; l++) {
    var convs = levels[l].conversations || [];
    for (var g = 0; g < convs.length; g++) {
      var lines = convs[g].lines || [];
      for (var n = 0; n < lines.length; n++) {
        if (lines[n].imageId) used[lines[n].imageId] = true;
      }
    }
  }

  var count = 0;
  for (var id in used) {
    var entry = imageMap[id];
    if (!entry || !entry.driveFileId || entry.imageBase64) continue;
    try {
      var file = DriveApp.getFileById(entry.driveFileId);
      var name = file.getName() || '';
      var dot = name.lastIndexOf('.');
      if (dot > 0) {
        entry.fileExt = name.substring(dot + 1).toLowerCase();
      }
      entry.imageBase64 = Utilities.base64Encode(file.getBlob().getBytes());
      count++;
    } catch (ex) {
      warnings.push('Catalog_Images dòng ' + entry._rowNum + ': Không đọc được file Drive "' + entry.driveFileId + '" (' + ex.message + ').');
    }
  }
  return count;
}

function findHeaderIndex(headerRow, nameLower) {
  if (!headerRow) return -1;
  for (var i = 0; i < headerRow.length; i++) {
    if (str(headerRow[i]).toLowerCase() === nameLower) return i;
  }
  return -1;
}

// Accepts either a card id or a characterId that has a rewardCardId.
function mapCharacterToCardId(charById, id) {
  if (!id) return id;
  return (charById[id] && charById[id].rewardCardId) ? charById[id].rewardCardId : id;
}

function splitList(v) {
  var s = str(v);
  if (!s) return [];
  return s.split(/[,;|]/).map(function (x) { return x.trim(); }).filter(function (x) { return x; });
}

function str(v) {
  if (v === null || v === undefined) return '';
  return String(v).trim();
}

function toInt(v, fallback) {
  var n = parseInt(v, 10);
  return isNaN(n) ? fallback : n;
}

function toFloat(v, fallback) {
  var n = parseFloat(String(v).replace(',', '.'));
  return isNaN(n) ? fallback : n;
}

function clamp01(n) {
  if (n < 0) return 0;
  if (n > 1) return 1;
  return Math.round(n * 10000) / 10000;
}

function toBool(v) {
  if (typeof v === 'boolean') return v;
  var s = str(v).toLowerCase();
  return s === 'true' || s === '1' || s === 'yes' || s === 'x';
}

function escapeHtml(text) {
  return String(text)
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;');
}
