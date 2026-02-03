// ================================
// CONFIG
// ================================
const API_BASE = "http://localhost:5236/api";

// ================================
// DOCUMENT READY
// ================================
$(document).ready(function () {
  loadGodowns();
  loadItems();
  loadCurrencies();
  loadEmployees();
  loadVoucher();

  $("#subItemId").on("change", onItemChange);
  $("#currencyId").on("change", onCurrencyChange);
});
// variable list
let details = [];
let editIndex = -1;

// ================================
// LOAD DROPDOWNS
// ================================

// Old all function
function loadGodowns() {
  $.get(`${API_BASE}/dropdowns/godowns`)
    .done(function (data) {
      const ddl = $("#godownId");
      ddl.empty();
      ddl.append(`<option value="">-- Select Warehouse --</option>`);

      data.forEach((x) => {
        ddl.append(`<option value="${x.godownId}">${x.godownName}</option>`);
      });
    })
    .fail(handleError);
}

function loadItems() {
  $.get(`${API_BASE}/dropdowns/items`)
    .done(function (data) {
      const ddl = $("#subItemId");
      ddl.empty();
      ddl.append(`<option value="">-- Select Item --</option>`);

      data.forEach((x) => {
        ddl.append(
          `<option
                        value="${x.subItemId}"
                        data-code="${x.subItemCode}"
                        data-unit="${x.unit}">
                        ${x.subItemName}
                     </option>`,
        );
      });
    })
    .fail(handleError);
}

function loadCurrencies() {
  $.get(`${API_BASE}/dropdowns/currencies`)
    .done(function (data) {
      const ddl = $("#currencyId");
      ddl.empty();
      ddl.append(`<option value="">-- Select Currency --</option>`);

      data.forEach((x) => {
        ddl.append(
          `<option
                        value="${x.currencyId}"
                        data-rate="${x.conversationRate}">
                        ${x.currencyName}
                     </option>`,
        );
      });
    })
    .fail(handleError);
}

function loadEmployees() {
  $.get(`${API_BASE}/dropdowns/employees`)
    .done(function (data) {
      const ddl = $("#employeeId");
      ddl.empty();
      ddl.append(`<option value="">-- Select Employee --</option>`);

      data.forEach((x) => {
        ddl.append(
          `<option value="${x.employeeId}">
                        ${x.employeeName}
                     </option>`,
        );
      });
    })
    .fail(handleError);
}
function loadVoucher() {
  $.get(`${API_BASE}/dropdowns/voucher-generate`, function (voucher) {
    $("#voucherNo").val(voucher);
  });
}

// Date
$(document).ready(function () {
  let d = new Date();

  let day = String(d.getDate()).padStart(2, "0");
  let month = String(d.getMonth() + 1).padStart(2, "0");
  let year = d.getFullYear();

  $("#damageDate").val(`${day}/${month}/${year}`);
});

// ================================
// CHANGE EVENTS
// ================================

function onItemChange() {
  const selected = $("#subItemId option:selected");

  const subItemId = selected.val();
  const subItemCode = selected.data("code");
  const unit = selected.data("unit");

  // UI fields
  $("#unit").val(unit || "");
  $("#itemCode").val(subItemCode || "");

  if (!subItemId) {
    $("#stockQty").val("");
    return;
  }

  $.get(`${API_BASE}/dropdowns/stock/${subItemCode}`)
    .done(function (stock) {
      $("#stockQty").val(stock);
    })
    .fail(handleError);
}

function onCurrencyChange() {
  const rate = $("#currencyId option:selected").data("rate");
  $("#exchangeRate").val(rate || 0);
}
function calculateAmount() {
  let qty = parseFloat($("#quantity").val()) || 0;
  let rate = parseFloat($("#rate").val()) || 0;
  let conv = parseFloat($("#exchangeRate").val()) || 1;

  let amountIn = qty * rate;
  
  let total = amountIn * conv;
  if(qty <=0 || rate <=0){
    amountIn = 0;
    total = 0;
  }

  $("#amountIn").val(amountIn.toFixed(2));
  $("#lineTotal").val(total.toFixed(2));
}

$("#quantity, #rate").on("keyup change", calculateAmount);

// ================================
// COMMON ERROR HANDLER
// ================================

function handleError(err) {
  console.error(err);
  // alert("API error occurred. Check console.");
}

//add button logic
$("#addBtn").on("click", function () {
  // Read Values from UI
  const godownId = $("#godownId").val();
  const godownText = $("#godownId option:selected").text();
  const selectedItem = $("#subItemId option:selected");
  const subItemId = selectedItem.val();
  const subItemName = selectedItem.text();
  const subItemCode = selectedItem.data("code");

  const batchNo = $("#batchNo").val() || "NA";

  const currencyId = $("#currencyId").val();
  const currencyText = $("#currencyId option:selected").text();

  const quantity = parseFloat($("#quantity").val());
  const rate = parseFloat($("#rate").val());
  const exchangeRate = parseFloat($("#exchangeRate").val());
  const amountIn = parseFloat($("#amountIn").val());
  const totalAmount = parseFloat($("#lineTotal").val());

  // Validations
  if (!godownId) {
    alert("Please select a warehouse.");
    return;
  }

  if (!subItemId) {
    alert("Please select an item.");
    return;
  }
  if (!currencyId) {
    alert("Please select a currency.");
    return;
  }
  if (!quantity || quantity <= 0) {
    alert("Please enter a valid quantity.");
    return;
  }

  const row = {
    godownId,
    godownText,
    subItemId,
    subItemName,
    subItemCode,
    batchNo,
    currencyId,
    currencyText,
    quantity,
    rate,
    exchangeRate,
    amountIn,
    totalAmount,
  };
  // pusht to array
  if(editIndex === -1){
    details.push(row);
  }else{
    details[editIndex] = row;
    editIndex = -1;
    $("#addBtn").text("Add");
  }

  renderTable();

  // Reset Fields
  clearForm();
});
function clearForm() {
  $("#godownId").val("");
  $("#subItemId").val("");
  $("#itemCode").val("");
  $("#stockQty").val("");
  $("#batchNo").val("");
  $("#currencyId").val("");
  $("#quantity").val("");
  $("#rate").val("");
  $("#exchangeRate").val("");
  $("#amountIn").val("");
  $("#lineTotal").val("");
  editIndex = -1;
  $("#addBtn").text("Add");
}


function renderTable() {
  const tbody = $("#detailsTableBody");
  tbody.empty();
  if (details.length === 0) {
    tbody.append(`
      <tr>
      <td colspan = "13" class="text-center text-muted py-3">
      No matching records found
      </td>
      </tr>
      `);
    return;
  }
  let grandTotal = 0;
  details.forEach((x, index) => {
    grandTotal += x.totalAmount;

    tbody.append(`
      <tr>
      <td>${index + 1}</td>
      <td>${x.godownText}</td>
      <td>${x.subItemName}</td>
      <td>${x.subItemCode}</td>
      <td>${x.batchNo}</td>
      <td>${x.currencyText}</td>
      <td class="text-end">${x.quantity}</td>
      <td class="text-end">${x.rate}</td>
      <td class="text-end">${x.amountIn.toFixed(2)} In ${x.currencyText}</td>
      <td class="text-end">${x.exchangeRate}</td>
      <td class="text-end">${x.totalAmount.toFixed(2)}</td>
      <td class="text-center">
      <i class="bi bi-pencil-square text-primary" onclick="editRow(${index})"
      style="cursor:pointer;"></i>
      </td>
      <td class = "text-center">
       <i class="bi bi-trash-fill text-danger" onclick="removeRow(${index})"
       style="cursor:pointer;"></i>
      </td>

      </tr>
      `);
  });
  $("#grandTotal").val(grandTotal.toFixed(2));
}

function editRow(index) {
  const x = details[index];
  editIndex = index;

  // Populate UI fields
  $("#godownId").val(x.godownId);
  $("#subItemId").val(x.subItemId).trigger("change");
  $("#batchNo").val(x.batchNo);
  $("#currencyId").val(x.currencyId).trigger("change");
  $("#quantity").val(x.quantity);
  $("#rate").val(x.rate);
  $("#exchangeRate").val(x.exchangeRate);
  $("#amountIn").val(x.amountIn.toFixed(2));
  $("#lineTotal").val(x.totalAmount.toFixed(2));
  calculateAmount();
  $("#addBtn").text("Update");
}

function removeRow(index) {
  if (!confirm("Are you sure to delete this row?")) {
    return;
  }
  details.splice(index, 1);
  renderTable();
}

$("#saveBtn").on("click", function () {
  // Validations
  if (details.length === 0) {
    alert("Please add at least one damage detail.");
    return;
  }
  const damageDate = $("#damageDate").val();
  const voucherNo = $("#voucherNo").val();
  
  const employeeId = $("#employeeId").val();
  const comments = $("#comments").val();
  if (!damageDate) {
    alert("Please select damage date.");
    return;
  }
  if (!employeeId) {
    alert("Please select an employee.");
    return;
  }
  // Calculation Total Amount
  let grandAmount = 0;
  details.forEach((x) => (grandAmount += x.totalAmount));

  // Prepare Payload
  const payload = {
    voucherNo: voucherNo || "NA",
    damageDate: damageDate,
    employeeId: parseInt(employeeId),
    comments: comments || "NA",
    totalAmount: grandAmount,
    details: details.map((x) => ({
      godownId: parseInt(x.godownId),
      subItemId: parseInt(x.subItemId),
      batchNo: x.batchNo,
      currencyId: parseInt(x.currencyId),
      quantity: x.quantity,
      rate: x.rate,
      exchangeRate: x.exchangeRate,
      amountIn: x.totalAmount,

      // amountIn: x.amountIn,
      // totalAmount: x.totalAmount,
    })),
  };
  console.log(payload);
  console.log("DETAILS COUNT:", payload.details.length);
  console.log(payload.details);
  // =========================
  // API CALL
  // =========================
  $.ajax({
    url: `${API_BASE}/stock-damage/save`,
    method: "POST",
    contentType: "application/json",
    data: JSON.stringify(payload),
    success: function () {
      alert("Stock Damage saved successfully.");

      // RESET UI
      details = [];
      renderTable();

      $("#stockDamageForm")[0].reset();
      $("#itemCode").val("");
      $("#unit").val("");
      $("#stockQty").val("");
      $("#exchangeRate").val("");
      $("#grandTotal").val("0.00");
    },
    error: function (err) {
      console.error(err);
      alert("Error occurred while saving data.");
    },
  });
});
// Validation Logic 
$("#quantity").on("input", function(){
  let val = $(this).val();
  if(val <=0){
    alert("Quantity cannot be negative or zero.");
    $(this).val("");
  }
});

$("#employeeId").on("change", function(){
  if($(this).val()!==""){
    $(this).prop("disabled", true);
  }
  // clearForm();

});
$("#empBtn").on("click", function(){
  $("#employeeId").prop("disabled", false);
  
});
