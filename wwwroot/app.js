const API = '/api/certificates';

const typeLabels = {
    declaration: 'Declaration of Conformity',
    greenpassport: 'Green Passport',
    typeapproval: 'Type Approval',
    productcert: 'Product Certificate'
};

function showPage(page) {
    document.getElementById('page-list').style.display = page === 'list' ? 'block' : 'none';
    document.getElementById('page-upload').style.display = page === 'upload' ? 'block' : 'none';
    if (page === 'list') loadCertificates();
}

async function loadCertificates() {
    const search = document.getElementById('search').value;
    const type = document.getElementById('filterType').value;

    let url = API + '?';
    if (search) url += `search=${encodeURIComponent(search)}&`;
    if (type) url += `type=${encodeURIComponent(type)}`;

    const res = await fetch(url);
    const certs = await res.json();
    const tbody = document.getElementById('certTable');

    if (certs.length === 0) {
        tbody.innerHTML = '<tr><td colspan="7">No certificates found.</td></tr>';
        return;
    }

    tbody.innerHTML = certs.map(c => {
        const expiry = new Date(c.expiryDate);
        const isExpired = expiry < new Date();
        const expiryStr = expiry.toLocaleDateString('no-NO');

        return `<tr>
            <td><span class="badge">${typeLabels[c.certificateType] || c.certificateType}</span></td>
            <td>${c.certificateNumber}</td>
            <td>${c.notifiedBody}</td>
            <td>${new Date(c.dateOfIssue).toLocaleDateString('no-NO')}</td>
            <td class="${isExpired ? 'expired' : ''}">${expiryStr}${isExpired ? ' ⚠️' : ''}</td>
            <td>${c.fileName}</td>
            <td><a class="download-btn" href="${API}/download/${c.id}">Download</a></td>
        </tr>`;
    }).join('');
}

async function uploadCertificate() {
    const msg = document.getElementById('uploadMsg');
    msg.className = '';
    msg.style.display = 'none';

    const file = document.getElementById('certFile').files[0];
    const number = document.getElementById('certNumber').value.trim();
    const body = document.getElementById('notifiedBody').value.trim();
    const issue = document.getElementById('dateOfIssue').value;
    const expiry = document.getElementById('expiryDate').value;

    if (!file || !number || !body || !issue || !expiry) {
        msg.textContent = 'Please fill in all fields and select a file.';
        msg.className = 'msg-err';
        return;
    }

    const formData = new FormData();
    formData.append('CertificateType', document.getElementById('certType').value);
    formData.append('CertificateNumber', number);
    formData.append('NotifiedBody', body);
    formData.append('DateOfIssue', issue);
    formData.append('ExpiryDate', expiry);
    formData.append('File', file);

    const res = await fetch(API, { method: 'POST', body: formData });

    if (res.ok) {
        msg.textContent = 'Certificate uploaded successfully!';
        msg.className = 'msg-ok';
        document.getElementById('certNumber').value = '';
        document.getElementById('notifiedBody').value = '';
        document.getElementById('dateOfIssue').value = '';
        document.getElementById('expiryDate').value = '';
        document.getElementById('certFile').value = '';
    } else {
        const err = await res.text();
        msg.textContent = 'Error: ' + err;
        msg.className = 'msg-err';
    }
}

// Last inn sertifikater når siden starter
loadCertificates();