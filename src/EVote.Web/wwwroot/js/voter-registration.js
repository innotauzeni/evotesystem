// Verification method toggle
document.addEventListener('DOMContentLoaded', function() {
    const verificationMethodSelect = document.getElementById('verificationMethod');
    if (verificationMethodSelect) {
        verificationMethodSelect.addEventListener('change', function() {
            const method = this.value;
            document.getElementById('idNumberSection').classList.add('d-none');
            document.getElementById('employeeSection').classList.add('d-none');
            document.getElementById('emailSection').classList.add('d-none');
            document.getElementById('apiSection').classList.add('d-none');

            switch(method) {
                case 'idNumber':
                    document.getElementById('idNumberSection').classList.remove('d-none');
                    break;
                case 'employeeNumber':
                    document.getElementById('employeeSection').classList.remove('d-none');
                    break;
                case 'email':
                    document.getElementById('emailSection').classList.remove('d-none');
                    break;
                case 'api':
                    document.getElementById('apiSection').classList.remove('d-none');
                    break;
            }
        });
    }

    // ID Number validation
    const idNumberInput = document.querySelector('input[name="idNumber"]');
    if (idNumberInput) {
        idNumberInput.addEventListener('input', function() {
            this.value = this.value.replace(/\D/g, '').slice(0, 13);
        });
    }

    // Verification form submission
    const verificationForm = document.getElementById('verificationForm');
    if (verificationForm) {
        verificationForm.addEventListener('submit', async function(e) {
            e.preventDefault();
            
            const formData = new FormData(this);
            const submitBtn = this.querySelector('button[type="submit"]');
            const originalText = submitBtn.innerHTML;
            submitBtn.disabled = true;
            submitBtn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Verifying...';

            try {
                const response = await fetch('/auth/verify-company', {
                    method: 'POST',
                    body: formData,
                    headers: {
                        'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                    }
                });

                const result = await response.json();

                if (result.success) {
                    document.getElementById('verificationResult').classList.remove('d-none');
                    document.querySelector('input[name="verificationToken"]').value = result.token;
                    
                    // Pre-fill form with verified data
                    if (result.voterData) {
                        document.querySelector('input[name="FirstName"]').value = result.voterData.firstName || '';
                        document.querySelector('input[name="LastName"]').value = result.voterData.lastName || '';
                        document.querySelector('input[name="Email"]').value = result.voterData.email || '';
                        document.querySelector('input[name="CompanyId"]').value = result.voterData.companyId || '';
                        document.querySelector('input[name="Department"]').value = result.voterData.department || '';
                        document.querySelector('input[name="EmployeeNumber"]').value = result.voterData.employeeNumber || '';
                    }
                } else {
                    if (typeof Swal !== 'undefined') {
                        Swal.fire({
                            icon: 'error',
                            title: 'Verification Failed',
                            text: result.message || 'Could not verify your eligibility. Please try again.',
                            confirmButtonColor: '#198754'
                        });
                    } else {
                        alert('Verification Failed: ' + (result.message || 'Could not verify your eligibility. Please try again.'));
                    }
                }
            } catch (error) {
                console.error('Verification error:', error);
                if (typeof Swal !== 'undefined') {
                    Swal.fire({
                        icon: 'error',
                        title: 'Error',
                        text: 'An error occurred during verification. Please try again.',
                        confirmButtonColor: '#198754'
                    });
                } else {
                    alert('An error occurred during verification. Please try again.');
                }
            } finally {
                submitBtn.disabled = false;
                submitBtn.innerHTML = originalText;
            }
        });
    }
});

function showRegistrationForm() {
    document.getElementById('registrationForm').classList.remove('d-none');
    const verificationForm = document.getElementById('verificationForm');
    if (verificationForm) {
        verificationForm.classList.add('d-none');
    }
    document.getElementById('verificationResult').classList.add('d-none');
    document.getElementById('registrationForm').scrollIntoView({ behavior: 'smooth' });
}
