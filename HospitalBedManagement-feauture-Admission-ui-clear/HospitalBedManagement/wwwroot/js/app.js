// HOSPITAL MANAGEMENT - SIMPLE CORE LOGIC
console.log("Hospital Management: System Loaded.");

// Global Error Handler for easier debugging
window.onerror = function (msg, url, line, col, error) {
    if (window.showNotification) showNotification("System Error: " + msg, "error");
    console.error("Critical Global Error:", { msg, url, line, col, error });
    return false;
};

let currentUpdateId = null;
window.allAdmissions = window.allAdmissions || [];
window.allBeds = window.allBeds || [];
window.waitingList = window.waitingList || [];

// Helper: robust admission id extractor (handles camelCase / PascalCase)
function getAdmissionId(adm) {
    if (!adm) return null;
    const raw = adm.id ?? adm.Id ?? adm.admissionId ?? adm.AdmissionId;
    const n = Number(raw);
    return Number.isFinite(n) && n > 0 ? n : null;
}

// Helper: robust admission bedId extractor
function getAdmissionBedId(adm) {
    if (!adm) return null;
    const raw = adm.bedId ?? adm.BedId ?? adm.bed?.id ?? adm.Bed?.id ?? adm.bed?.Id ?? adm.Bed?.Id;
    const n = Number(raw);
    return Number.isFinite(n) && n > 0 ? n : null;
}

// Deduplicate admissions array by id (keeps first)
function dedupeAdmissions(arr) {
    if (!Array.isArray(arr)) return [];
    const seen = new Set();
    return arr.filter(a => {
        const id = getAdmissionId(a);
        if (!id) return false;
        if (seen.has(id)) return false;
        seen.add(id);
        // normalize property to camelCase id for client usage
        a.id = id;
        return true;
    });
}

window.closeModal = function (id) {
    const m = document.getElementById(id);
    if (m) m.style.display = 'none';
};

// Replace toast notifications with native alert dialog
window.showNotification = function (message, type = 'info') {
    try {
        // Show native alert so the user must acknowledge it
        alert(String(message ?? ''));
        // Keep console logs for debugging
        console.log(`Notification [${type}]:`, message);
    } catch (e) {
        // Fallback: console only
        console.error("showNotification failed:", e, message);
    }
};

let connection = null;
if (typeof signalR !== 'undefined') {
    try {
        connection = new signalR.HubConnectionBuilder()
            .withUrl("/bedHub")
            .withAutomaticReconnect()
            .build();
    } catch (e) {
        console.error("SignalR failed to initialize:", e);
    }
} else {
    console.warn("SignalR library not loaded. Live sync will be disabled.");
}

async function startSignalR() {
    if (!connection) return;
    try {
        await connection.start();
        console.log("Live Sync: Active");
    } catch (err) {
        setTimeout(startSignalR, 5000);
    }
}

if (connection) {
    connection.on("ReceiveBedUpdate", (bed) => {
        if (!window.allBeds) return;
        const idx = allBeds.findIndex(b => b.id === bed.id);
        if (idx !== -1) allBeds[idx] = bed;
        else allBeds.push(bed);
        renderLiveBedsGrid();
        populateBedSelects();
        updateDashboardStats();
    });

    connection.on("ReceiveAdmissionUpdate", (adm) => {
        if (!window.allAdmissions) return;
        console.log("DEBUG: Received Admission Update:", adm);

        const incomingId = getAdmissionId(adm);
        if (!incomingId) {
            console.warn("ReceiveAdmissionUpdate: incoming admission has no numeric id", adm);
            return;
        }

        // Use numeric id match regardless of casing
        const idx = allAdmissions.findIndex(a => getAdmissionId(a) === incomingId);
        if (idx !== -1) {
            // merge values into existing entry, keep normalized id field
            allAdmissions[idx] = { ...allAdmissions[idx], ...adm, id: incomingId };
        } else {
            // Normalize incoming admission id property then push
            adm.id = incomingId;
            allAdmissions.push(adm);
        }

        updateDashboardStats();
        updatePatientListRow(adm);
    });

    connection.on("ReceiveAdmissionRemove", (id) => {
        if (!window.allAdmissions) return;
        const numericId = Number(id);
        if (!Number.isFinite(numericId)) return;
        const idx = allAdmissions.findIndex(a => getAdmissionId(a) === numericId);
        if (idx !== -1) allAdmissions.splice(idx, 1);

        updateDashboardStats();
        removePatientListRow(numericId);
    });
}

function updatePatientListRow(adm) {
    if (!adm) return;
    const id = getAdmissionId(adm);
    if (!id) return;
    const row = document.querySelector(`tr[data-adm-id="${id}"]`);
    if (!row) return;

    console.log("DEBUG: Updating DOM row for Patient:", id);

    // Update Bed (Location)
    const bed = adm.bed || adm.Bed;
    const locCell = row.cells[0]?.querySelector('span');
    if (locCell && bed) {
        locCell.innerText = bed.bedNumber || bed.BedNumber || "N/A";
    }

    // Update Admission Time
    const admTime = adm.admissionDate || adm.AdmissionDate;
    const timeCell = row.cells[3]?.querySelector('span');
    if (timeCell && admTime) {
        const d = new Date(admTime);
        if (!isNaN(d.getTime())) {
            timeCell.innerText = d.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
        }
    }

    // Update Predicted Discharge Date
    const predDate = adm.predictedDischargeDate || adm.PredictedDischargeDate;
    const dateCell = row.cells[5]?.querySelector('span');
    if (dateCell && predDate) {
        const d = new Date(predDate);
        if (!isNaN(d.getTime())) {
            dateCell.innerText = d.toLocaleDateString();
        }
    }
}

function removePatientListRow(id) {
    const row = document.querySelector(`tr[data-adm-id="${id}"]`);
    if (row) row.remove();
}

function updateDashboardStats() {
    if (!window.allBeds || !window.allAdmissions) return;

    const totalEl = document.getElementById('stat-total-beds');
    const activeEl = document.getElementById('stat-active-patients');
    const waitEl = document.getElementById('stat-waiting-list');

    if (totalEl) totalEl.innerText = allBeds.length;
    if (activeEl) activeEl.innerText = allAdmissions.filter(a => !((a.isDischarged ?? a.IsDischarged) === true)).length;
    if (waitEl) waitEl.innerText = window.waitingList ? waitingList.length : 0;
}

// --- NAVIGATION ---
// --- NAVIGATION (Legacy Wrapper) ---
window.switchView = function (viewId, btn) {
    console.log("Legacy switchView called for:", viewId);
    // Since we are now multi-page, most links are <a> tags. 
    // This function can now be a redirect fallback if needed.
    const urlMap = {
        'liveBeds': '/Home/LiveBeds',
        'patientList': '/Home/Patients',
        'newAdmission': '/Home/Registration',
        'waitingList': '/Home/Waitlist',
        'dischargedList': '/Home/Archive'
    };
    if (urlMap[viewId]) window.location.href = urlMap[viewId];
};

// --- STAY EXTENSION ---
window.openExtendStay = function (id) {
    try {
        const idNum = parseInt(id);
        console.log("DEBUG: openExtendStay initialization for ID:", idNum);

        if (!window.allAdmissions || allAdmissions.length === 0) {
            console.error("Admissions cache is empty or missing. Try refreshing the page.");
            showNotification("Data error: No patient records locally available. Reloading recommended.", "error");
            return;
        }

        const adm = allAdmissions.find(a => getAdmissionId(a) === idNum);
        if (!adm) {
            console.error("Record NOT FOUND in active cache:", idNum, "Cache size:", allAdmissions.length);
            showNotification(`Could not find record #${idNum}. Refreshing recommended.`, "error");
            return;
        }

        window.currentUpdateId = idNum;
        console.log("DEBUG: Patient identified. Ready for state update.", { id: idNum, patient: adm.patient?.name });
        const modal = document.getElementById('extendStayModal');
        if (!modal) {
            console.error("Modal 'extendStayModal' missing from DOM.");
            return;
        }
        modal.style.display = 'block';

        // Set Labels
        const nameEl = document.getElementById('extendPatientName');
        const infoEl = document.getElementById('extendPatientInfo');
        const patient = adm.patient || adm.Patient;
        if (nameEl) nameEl.innerText = patient?.name || patient?.Name || "Patient #" + id;

        const bed = adm.bed || adm.Bed;
        const bedNum = bed?.bedNumber || bed?.BedNumber || "?";
        const predDate = adm.predictedDischargeDate || adm.PredictedDischargeDate;
        const currentProbableDate = predDate ? new Date(predDate).toLocaleDateString() : "Not set";
        if (infoEl) infoEl.innerText = `Unit ${bedNum} | Current Discharge: ${currentProbableDate}`;

        // Date Logic
        const dateInput = document.getElementById('extendNewDate');
        if (dateInput) {
            let suggestDate = predDate ? new Date(predDate) : new Date();
            if (isNaN(suggestDate.getTime())) suggestDate = new Date();

            // Suggest +5 days from current predicted or today
            suggestDate.setDate(suggestDate.getDate() + 5);
            dateInput.value = suggestDate.toISOString().split('T')[0];
            dateInput.min = new Date().toISOString().split('T')[0];
        }

        populateBedSelects();

        const bedSel = document.getElementById('extendBedSelect');
        if (bedSel) bedSel.value = adm.bedId || adm.BedId || "";

    } catch (e) {
        console.error("DEBUG: Error in openExtendStay -", e);
        showNotification("Failed to open extension window.", "error");
    }
};

window.confirmExtendStay = async function () {
    const btn = document.querySelector('#extendStayModal .btn-primary');
    const oldText = btn?.innerText || "SAVE CHANGES";

    try {
        const dateVal = document.getElementById('extendNewDate')?.value;
        const bedVal = document.getElementById('extendBedSelect')?.value;

        if (!dateVal) {
            showNotification("Please select a valid date.", "warning");
            return;
        }

        if (btn) {
            btn.innerText = "SAVING...";
            btn.disabled = true;
        }

        const currentId = window.currentUpdateId;
        if (!currentId) {
            console.error("CRITICAL STATE ERROR: window.currentUpdateId is MISSING during save.");
            showNotification("Session error. Please reopen the patient window.", "error");
            return;
        }

        const formData = new FormData();
        formData.append("id", currentId);
        formData.append("predictedDischargeDate", dateVal);
        if (bedVal && bedVal !== "") {
            formData.append("bedId", bedVal);
        }

        console.log(`DEBUG: Initiating API Update for Patient #${currentId}...`, { date: dateVal, bed: bedVal });

        const resp = await fetch('/Admissions/Update', {
            method: 'POST',
            body: formData
        });

        if (!resp.ok) {
            const txt = await resp.text();
            throw new Error(`Server Error (${resp.status}): ${txt.substring(0, 100)}`);
        }

        const result = await resp.json();

        if (result.success) {
            showNotification(result.message, "success");
            closeModal('extendStayModal');

            // Failsafe sync reload
            setTimeout(() => {
                if (window.location.pathname.toLowerCase().includes('patients')) {
                    window.location.reload();
                }
            }, 1500);

        } else {
            showNotification(result.message || "Update failed.", "error");
        }

    } catch (e) {
        console.error("AJAX Error in confirmExtendStay:", e);
        showNotification("Critical save error. Please [RELOAD PAGE] and try again.", "error");
    } finally {
        if (btn) {
            btn.innerText = "SAVE CHANGES";
            btn.disabled = false;
        }
    }
};

// --- DATA RENDERING ---
function renderLiveBedsGrid() {
    const container = document.querySelector('.ward-zones-container');
    if (!container || !window.allBeds) return;

    // Redraw all ward blocks
    container.innerHTML = '';

    const wards = [...new Set(allBeds.map(b => getWardName(b.ward)))].sort();

    wards.forEach(wardName => {
        const beds = allBeds.filter(b => getWardName(b.ward) === wardName && b.status !== 3);
        const freeCount = beds.filter(b => b.status === 0).length;

        const block = document.createElement('div');
        block.className = 'ward-block glass-card';
        block.innerHTML = `
            <div class="ward-info">
                <h2>${wardName}</h2>
                <span class="vacancy-tag">${freeCount} Vacant</span>
            </div>
            <div class="bed-grid-simple"></div>
        `;

        const grid = block.querySelector('.bed-grid-simple');
        beds.forEach(bed => {
            let statusClass = 'is-occupied';
            let label = 'Occupied';

            if (bed.status === 0) { statusClass = 'is-available'; label = 'Available'; }
            else if (bed.status === 2) { statusClass = 'is-cleaning'; label = 'Cleaning'; }
            else if (bed.status === 3) { statusClass = 'is-maintenance'; label = 'Maintenance'; }

            const item = document.createElement('div');
            item.className = `bed-item ${statusClass}`;
            item.onclick = () => openBedDetails(bed.id);
            item.innerHTML = `
                <div class="bed-number">${bed.bedNumber}</div>
                <div class="bed-label">${label}</div>
            `;
            grid.appendChild(item);
        });

        container.appendChild(block);
    });
}

window.openBedDetails = function (bedId) {
    const bed = allBeds.find(b => b.id === bedId);
    if (!bed) return;

    const modal = document.getElementById('bedModal');
    const body = document.getElementById('modalBody');
    if (!modal || !body) return;

    modal.style.display = 'block';

    // Find the active admission for this bed (match admission.bedId / BedId and not discharged)
    const adm = allAdmissions.find(a => {
        const aBedId = getAdmissionBedId(a);
        const discharged = (a.isDischarged ?? a.IsDischarged) === true;
        return aBedId === bedId && !discharged;
    });

    const patientName = adm ? (adm.patient?.name || adm.Patient?.Name || 'Unknown Patient') : 'No Patient Found';
    console.log("DEBUG: Bed Details Open", { bedId, adm, patientName });

    let html = `<h2 style="font-family:'Outfit'; margin-bottom:10px; color:#111827;">Unit ${bed.bedNumber}</h2>
                <p style="color:var(--text-muted); font-weight:600; text-transform:uppercase; font-size:0.75rem;">${getWardName(bed.ward)} | Room ${bed.roomNumber}</p>
                <div style="margin:20px 0; border-top:1px solid var(--border-glass);"></div>`;

    if (bed.status === 1 && adm) {
        html += `
            <div style="background:rgba(239, 68, 68, 0.05); padding:20px; border-radius:15px; margin-bottom:20px; border: 1px solid rgba(239, 68, 68, 0.1);">
                <p style="font-size:0.7rem; font-weight:700; color:var(--status-occupied); margin-bottom:5px; text-transform:uppercase; letter-spacing:0.5px;">Patient Occupied</p>
                <p style="font-size:1.25rem; font-weight:700; color:#111827; font-family:'Outfit';">${patientName}</p>
            </div>
            <div style="display:flex; gap:12px;">
                <button class="btn-primary btn-sml" style="flex:1; background:rgba(239, 68, 68, 0.1); color:var(--status-occupied); border:1px solid rgba(239, 68, 68, 0.2);" onclick="executeDischarge(${getAdmissionId(adm)})">Discharge</button>
                <button class="btn-primary btn-sml" style="flex:1;" onclick="closeModal('bedModal'); openExtendStay(${getAdmissionId(adm)})">Modify Stay</button>
            </div>
        `;
    } else if (bed.status === 2) {
        html += `
            <div style="background:rgba(245, 158, 11, 0.05); padding:20px; border-radius:15px; margin-bottom:20px; text-align:center; border: 1px solid rgba(245, 158, 11, 0.1);">
                <p style="font-weight:700; color:var(--status-cleaning); font-size:1.1rem;">Status: Cleaning</p>
            </div>
            <button class="btn-primary" style="width:100%;" onclick="executeCompleteCleaning(${bed.id})">AUTHORIZE FOR USE</button>
        `;
    } else {
        html += `
            <div style="background:rgba(16, 185, 129, 0.05); padding:20px; border-radius:15px; margin-bottom:20px; text-align:center; border: 1px solid rgba(16, 185, 129, 0.1);">
                <p style="font-weight:700; color:var(--status-available); font-size:1.1rem;">Ready for Allocation</p>
            </div>
            <button class="btn-primary" style="width:100%; shadow:0 8px 20px var(--primary-glow);" onclick="closeModal('bedModal'); switchView('newAdmission'); setBedSelection(${bed.id});">START INTAKE</button>
        `;
    }
    body.innerHTML = html;
};

// --- OPERATIONS ---
window.executeDischarge = function (id) {
    if (!id) return;
    const f = document.getElementById('dischargeForm');
    const i = document.getElementById('dischargeAdmissionId');
    if (f && i) { i.value = id; f.submit(); }
};

window.executeCompleteCleaning = function (bedId) {
    if (!bedId) return;
    const f = document.getElementById('completeCleaningForm');
    const i = document.getElementById('completeCleaningBedId');
    if (f && i) { i.value = bedId; f.submit(); }
};

window.setBedSelection = function (bedId) {
    const s = document.getElementById('bedSelect');
    if (s) s.value = bedId;
};

window.assignFromGrid = function (bedId, el) {
    // We now allow selecting busy beds for waitlisting
    window.setBedSelection(bedId);
    document.querySelectorAll('.bed-dot').forEach(b => b.classList.remove('selected'));
    el.classList.add('selected');
};

function populateBedSelects() {
    const selects = [
        document.getElementById('bedSelect'),
        document.getElementById('promoteBedSelect'),
        document.getElementById('extendBedSelect')
    ];
    if (!window.allBeds) return;

    selects.forEach(s => {
        if (!s) return;
        const cur = s.value;
        s.innerHTML = '<option value="">-- Select Bed --</option>';

        const sortedBeds = [...allBeds].sort((a, b) => {
            try {
                const bA = a.bedNumber ? String(a.bedNumber) : "";
                const bB = b.bedNumber ? String(b.bedNumber) : "";
                const numA = parseInt(bA.replace(/\D/g, '')) || 0;
                const numB = parseInt(bB.replace(/\D/g, '')) || 0;
                return numA - numB;
            } catch (e) { return 0; }
        });

        sortedBeds.forEach(b => {
            const isAvailable = b.status === 0;

            // Filter for extendBedSelect: only show available beds OR the bed the patient is already in
            if (s.id === 'extendBedSelect' && currentUpdateId && window.allAdmissions) {
                const adm = allAdmissions.find(x => (x.id || x.Id) == currentUpdateId);
                const currentBedId = adm?.bedId || adm?.BedId;
                const bedId = b.id || b.Id;
                if (!isAvailable && bedId != currentBedId) return;
            }

            const statusText = isAvailable ? "(Available)" : "(Occupied)";
            const o = document.createElement('option');
            o.value = b.id;
            o.innerText = `Unit ${b.bedNumber} - ${statusText} [${getWardName(b.ward)}]`;
            s.appendChild(o);
        });

        // Add General Waitlist option
        if (s.id === 'bedSelect') {
            const o = document.createElement('option');
            o.value = "-1";
            o.innerText = "-- ADD TO GENERAL WAITING LIST --";
            s.appendChild(o);
        }

        if (cur) s.value = cur;
    });
}

// --- WAITLIST ---
let currentPromoteId = null;
window.openPromote = function (id) {
    const e = waitingList.find(x => x.id === id);
    if (!e) return;
    currentPromoteId = id;

    const modal = document.getElementById('promoteModal');
    document.getElementById('promotePatientName').innerText = e.patientName;
    document.getElementById('promotePatientCondition').innerText = e.medicalCondition;

    if (modal) modal.style.display = 'block';
    populateBedSelects();
};

// Replaced the old full-form submit with AJAX so server JSON responses are shown as alerts
window.confirmPromote = async function () {
    try {
        const bedId = document.getElementById('promoteBedSelect')?.value;
        if (!bedId || !currentPromoteId) {
            showNotification("Select a unit first.", "warning");
            return;
        }

        const formData = new FormData();
        formData.append("id", currentPromoteId);
        formData.append("bedId", bedId);

        const resp = await fetch('/Admissions/Promote', {
            method: 'POST',
            body: formData,
            headers: {
                'X-Requested-With': 'XMLHttpRequest' // server will return JSON when this header exists
            }
        });

        if (!resp.ok) {
            const text = await resp.text();
            throw new Error(`Server Error (${resp.status}): ${text.substring(0, 200)}`);
        }

        let result;
        try {
            result = await resp.json();
        } catch (e) {
            // If server returned a redirect HTML (non-AJAX path), fall back to full navigation
            window.location.reload();
            return;
        }

        if (result.success) {
            showNotification(result.message || "Operation successful.", "success");
            closeModal('promoteModal');
            // keep conservative: refresh to ensure server state and SignalR sync
            setTimeout(() => window.location.reload(), 700);
        } else {
            showNotification(result.message || "Operation failed.", "error");
        }
    } catch (e) {
        console.error("Promote AJAX error:", e);
        showNotification("Could not complete allocation. Try again.", "error");
    }
};

window.confirmPromoteOld = function () {
    // fallback in case you need non-AJAX behavior: submits hidden form
    const bedId = document.getElementById('promoteBedSelect')?.value;
    if (!bedId || !currentPromoteId) return;

    const f = document.getElementById('promoteForm');
    document.getElementById('promoteWaitlistId').value = currentPromoteId;
    document.getElementById('promoteBedId').value = bedId;
    f.submit();
};

// --- LAUNCH LOGIC ---
window.launchApp = function (targetView) {
    console.log("Launching Application with View:", targetView);
    const app = document.querySelector('.hospital-app');
    if (app) app.classList.add('app-launched');

    // Switch to target or default view
    const view = targetView || localStorage.getItem('active_page') || 'liveBeds';
    switchView(view);
};

// --- INIT ---
document.addEventListener('DOMContentLoaded', () => {
    // Ensure bed selects and signalr start
    populateBedSelects();
    startSignalR();

    // De-duplicate any admissions hydrated from the server to avoid duplicate rows
    try {
        window.allAdmissions = dedupeAdmissions(window.allAdmissions);
    } catch (e) {
        console.warn("Admission dedupe failed:", e);
    }

    // Auto predicted date
    const cond = document.getElementById('patientCondition');
    if (cond) {
        cond.oninput = () => {
            const val = cond.value.toLowerCase();
            let d = new Date();
            let days = 3;
            if (val.includes('critical')) days = 14;
            else if (val.includes('surgery')) days = 7;
            d.setDate(d.getDate() + days);
            const dateInput = document.getElementById('predictedDischarge');
            if (dateInput) dateInput.value = d.toISOString().split('T')[0];
        };
    }

    // Multi-page navigation title sync (optional since layout handles it)
    const titleEl = document.getElementById('page-title');
    if (titleEl && !titleEl.innerText.trim()) {
        const path = window.location.pathname.toLowerCase();
        if (path.includes('livebeds')) titleEl.innerText = 'Live Beds';
        else if (path.includes('patients')) titleEl.innerText = 'Patient List';
        else if (path.includes('registration')) titleEl.innerText = 'Admission';
        else if (path.includes('waitlist')) titleEl.innerText = 'Waiting List';
        else if (path.includes('archive')) titleEl.innerText = 'Discharged Patients';
        else titleEl.innerText = 'Dashboard';
        // Verify Modals
        const requiredModals = ['extendStayModal', 'bedModal', 'promoteModal'];
        requiredModals.forEach(mId => {
            if (!document.getElementById(mId)) {
                console.warn(`System Check: Modal '${mId}' missing from current view.`);
            }
        });

        console.log("Hospital Management: Initialization Complete.");
    }
});

function getWardName(v) { return ['General', 'ICU', 'Emergency', 'Surgical'][v] || 'Ward'; }
