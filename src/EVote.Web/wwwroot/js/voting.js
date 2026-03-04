 let currentStep = 1;
    let companyVerificationApiUrl = '';
    let isCompanyVerified = false;
    
    $(document).ready(function() {
        loadCompanies();
        
        $('#voterPassword').on('input', function() {
            checkPasswordStrength($(this).val());
        });
        
        $('#voterRegistrationForm').on('submit', function(e) {
            e.preventDefault();
            submitRegistration();
        });
        
        // Auto-generate username from email
        $('#voterEmail').on('change', function() {
            var email = $(this).val();
            if (email && !$('#voterUsername').val()) {
                var username = email.split('@')[0];
                $('#voterUsername').val(username);
            }
        });
    });

    function loadCompanies() {
        $.get('/api/companies/active', function(companies) {
            $.each(companies, function(i, company) {
                $('#voterCompanyId').append(
                    `<option value="${company.id}" data-verification-method="${company.verificationMethod}">${company.name}</option>`
                );
            });
        });
    }

    function verifyCompany() {
        var companyId = $('#voterCompanyId').val();
        if (!companyId) {
            $('#companyVerificationStatus').hide();
            $('#companyDetails').hide();
            $('#verificationFields').hide();
            $('#verifyCompanyBtn').prop('disabled', true);
            isCompanyVerified = false;
            return;
        }
        
        $('#companyVerificationStatus').show();
        $('#verificationSpinner').show();
        $('#verificationResult').html('');
        $('#verifyCompanyBtn').prop('disabled', true);
        
        $.get(`/api/companies/${companyId}/verification-config`, function(config) {
            $('#verificationSpinner').hide();
            $('#companyDetails').show();
            $('#verificationFields').show();
            
            $('#companyNameDisplay').text(config.companyName);
            $('#companyIndustryDisplay').text(config.industry || 'N/A');
            $('#companyVerificationMethodDisplay').text(config.verificationMethod);
            
            // Set up verification fields based on method
            setupVerificationFields(config);
        });
    }

    function setupVerificationFields(config) {
        var verificationMethod = config.verificationMethod;
        var fieldsHtml = '';
        
        switch(verificationMethod) {
            case 'EmployeeId':
                $('#verificationFieldLabel').text('Employee ID *');
                $('#verificationHelp').text('Enter your official employee ID from HR system');
                $('#verificationValue').attr('placeholder', 'e.g., EMP001234');
                $('#verifyCompanyBtn').prop('disabled', false);
                break;
                
            case 'EmailDomain':
                $('#verificationFieldLabel').text('Work Email *');
                $('#verificationHelp').text('Enter your work email (must be from company domain)');
                $('#verificationValue').attr('placeholder', 'e.g., yourname@company.com');
                $('#verifyCompanyBtn').prop('disabled', false);
                break;
                
            case 'ApiIntegration':
                $('#verificationFieldLabel').text('API Key/Reference *');
                $('#verificationHelp').text('Enter the API key or reference provided by your company');
                $('#verificationValue').attr('placeholder', 'Enter your verification token');
                $('#verifyCompanyBtn').prop('disabled', false);
                break;
                
            case 'Manual':
                $('#verificationFieldLabel').text('Employee ID / Badge Number *');
                $('#verificationHelp').text('Enter your employee ID or badge number for manual verification');
                $('#verificationValue').attr('placeholder', 'Enter your ID number');
                $('#verifyCompanyBtn').prop('disabled', false);
                break;
        }
        
        $('#verificationValue').val('');
        isCompanyVerified = false;
    }

    $('#verifyCompanyBtn').on('click', function() {
        var companyId = $('#voterCompanyId').val();
        var verificationMethod = $('#voterCompanyId').find(':selected').data('verification-method');
        var verificationValue = $('#verificationValue').val();
        
        if (!verificationValue) {
            toastr.error('Please enter the required verification information');
            return;
        }
        
        $('#verificationSpinner').show();
        $('#verificationResult').html('');
        
        $.ajax({
            url: '/api/companies/verify-voter',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({
                companyId: companyId,
                verificationMethod: verificationMethod,
                verificationValue: verificationValue
            }),
            success: function(response) {
                $('#verificationSpinner').hide();
                if (response.isValid) {
                    $('#verificationAlert').removeClass('alert-danger').addClass('alert-success');
                    $('#verificationResult').html(`
                        <div>
                            <strong><i class="fas fa-check-circle me-2"></i>Verification Successful!</strong>
                            <p class="mb-0 small">${response.message}</p>
                        </div>
                    `);
                    isCompanyVerified = true;
                    $('#verifyCompanyBtn').prop('disabled', true);
                    $('#verifyCompanyBtn').html('<i class="fas fa-check-circle me-2"></i>Verified');
                } else {
                    $('#verificationAlert').removeClass('alert-success').addClass('alert-danger');
                    $('#verificationResult').html(`
                        <div>
                            <strong><i class="fas fa-times-circle me-2"></i>Verification Failed</strong>
                            <p class="mb-0 small">${response.message}</p>
                        </div>
                    `);
                    isCompanyVerified = false;
                }
            },
            error: function(xhr) {
                $('#verificationSpinner').hide();
                $('#verificationAlert').removeClass('alert-success').addClass('alert-danger');
                $('#verificationResult').html(`
                    <div>
                        <strong><i class="fas fa-times-circle me-2"></i>Verification Error</strong>
                        <p class="mb-0 small">${xhr.responseJSON?.message || 'An error occurred during verification'}</p>
                    </div>
                `);
                isCompanyVerified = false;
            }
        });
    });

    function checkPasswordStrength(password) {
        var strength = 0;
        var feedback = [];
        
        if (password.length >= 8) {
            strength += 25;
        } else {
            feedback.push('at least 8 characters');
        }
        
        if (/[A-Z]/.test(password)) {
            strength += 25;
        } else {
            feedback.push('an uppercase letter');
        }
        
        if (/[a-z]/.test(password)) {
            strength += 25;
        } else {
            feedback.push('a lowercase letter');
        }
        
        if (/[0-9]/.test(password)) {
            strength += 25;
        } else {
            feedback.push('a number');
        }
        
        var $bar = $('#passwordStrengthBar');
        var $text = $('#passwordStrengthText');
        
        $bar.removeClass('bg-danger bg-warning bg-info bg-success');
        
        if (strength <= 25) {
            $bar.addClass('bg-danger');
            $text.text('Weak - Add ' + feedback.join(', '));
        } else if (strength <= 50) {
            $bar.addClass('bg-warning');
            $text.text('Fair - Add more complexity');
        } else if (strength <= 75) {
            $bar.addClass('bg-info');
            $text.text('Good - Almost there');
        } else {
            $bar.addClass('bg-success');
            $text.text('Strong password');
        }
    }

    function nextStep(step) {
        if (step === 1) {
            // Validate step 1
            if (!$('#voterFirstName').val() || !$('#voterLastName').val() || 
                !$('#voterEmail').val() || !$('#voterPhone').val() || 
                !$('#voterDOB').val() || !$('#voterNationalId').val()) {
                toastr.error('Please fill in all required fields');
                return;
            }
            
            // Validate email format
            var email = $('#voterEmail').val();
            if (!isValidEmail(email)) {
                toastr.error('Please enter a valid email address');
                return;
            }
            
            $('#step1').hide();
            $('#step2').show();
            $('.step[data-step="1"]').addClass('completed');
            $('.step[data-step="2"]').addClass('active');
            currentStep = 2;
        } else if (step === 2) {
            if (!isCompanyVerified) {
                toastr.error('Please verify your company before proceeding');
                return;
            }
            
            $('#step2').hide();
            $('#step3').show();
            $('.step[data-step="2"]').addClass('completed');
            $('.step[data-step="3"]').addClass('active');
            currentStep = 3;
        }
    }

    function prevStep(step) {
        if (step === 2) {
            $('#step2').hide();
            $('#step1').show();
            $('.step[data-step="2"]').removeClass('active');
            $('.step[data-step="1"]').removeClass('completed').addClass('active');
            currentStep = 1;
        } else if (step === 3) {
            $('#step3').hide();
            $('#step2').show();
            $('.step[data-step="3"]').removeClass('active');
            $('.step[data-step="2"]').removeClass('completed').addClass('active');
            currentStep = 2;
        }
    }

    function submitRegistration() {
        var password = $('#voterPassword').val();
        var confirmPassword = $('#voterConfirmPassword').val();
        
        if (password !== confirmPassword) {
            toastr.error('Passwords do not match');
            return;
        }
        
        if (password.length < 8) {
            toastr.error('Password must be at least 8 characters');
            return;
        }
        
        var formData = {
            firstName: $('#voterFirstName').val(),
            lastName: $('#voterLastName').val(),
            email: $('#voterEmail').val(),
            phoneNumber: $('#voterPhone').val(),
            dateOfBirth: $('#voterDOB').val(),
            nationalId: $('#voterNationalId').val(),
            address: $('#voterAddress').val(),
            companyId: $('#voterCompanyId').val(),
            userName: $('#voterUsername').val(),
            password: password,
            employeeId: $('#verificationValue').val()
        };
        
        $.ajax({
            url: '/api/auth/register-voter',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(formData),
            success: function(response) {
                $('#successModal').modal('show');
            },
            error: function(xhr) {
                toastr.error(xhr.responseJSON?.message || 'Registration failed. Please try again.');
            }
        });
    }

    function isValidEmail(email) {
        var re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return re.test(email);
    }

    function togglePassword(inputId) {
        var input = document.getElementById(inputId);
        input.type = input.type === 'password' ? 'text' : 'password';
    }

    function showTerms() {
        $('#termsModal').modal('show');
    }

    function showPrivacy() {
        $('#privacyModal').modal('show');
    }
