// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

AOS.init({ duration: 700, once: true, offset: 60 });
// demo form submit — sends JSON to /api/demo (backend endpoint)
const demoForm = document.getElementById('demoForm');
const demoStatus = document.getElementById('demoStatus');
demoForm.addEventListener('submit', async (e) => {
    e.preventDefault();
    const formData = new FormData(demoForm);
    const payload = Object.fromEntries(formData.entries());
    try {
        const res = await fetch('/api/demo', {
            method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(payload)
        });
        if (res.ok) { demoStatus.style.display = 'block'; demoForm.reset(); setTimeout(() => demoStatus.style.display = 'none', 4000); }
        else throw new Error('Network');
    } catch (err) { alert('Failed to send request. If running locally, start backend at /api/demo'); }
});

// resume upload — sends FormData to /api/upload-resume
const uploadBtn = document.getElementById('uploadBtn');
const resumeFile = document.getElementById('resumeFile');
const uploadStatus = document.getElementById('uploadStatus');
uploadBtn.addEventListener('click', async () => {
    const file = resumeFile.files[0];
    if (!file) { alert('Please select a resume file first.'); return; }
    const fd = new FormData(); fd.append('resume', file);
    try {
        const res = await fetch('/api/upload-resume', { method: 'POST', body: fd });
        if (res.ok) { uploadStatus.style.display = 'block'; resumeFile.value = ''; setTimeout(() => uploadStatus.style.display = 'none', 3500); }
        else throw new Error('Upload failed');
    } catch (err) { alert('Upload failed — start backend or check network.'); }
});

// basic bootstrap validation
(() => {
    'use strict'
    const forms = document.querySelectorAll('.needs-validation')
    Array.from(forms).forEach(form => {
        form.addEventListener('submit', event => {
            if (!form.checkValidity()) {
                event.preventDefault(); event.stopPropagation();
            }
            form.classList.add('was-validated')
        }, false)
    })
})()