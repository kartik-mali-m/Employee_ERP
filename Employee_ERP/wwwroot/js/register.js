
        document.getElementById("regForm").addEventListener("submit", function(e) {

            let isValid = true;

            // INPUT FIELDS
            let fullName = document.getElementById("fullName");
            let email = document.getElementById("email");
            let password = document.getElementById("password");

            // ERROR LABELS
            let nameErr = document.getElementById("nameError");
            let emailErr = document.getElementById("emailError");
            let passErr = document.getElementById("passwordError");

            // Reset errors
            nameErr.style.display = "none";
            emailErr.style.display = "none";
            passErr.style.display = "none";

            // NAME VALIDATION (ONLY LETTERS + SPACES)
            let namePattern = /^[A-Za-z ]+$/;
            if (fullName.value.trim() === "" || !namePattern.test(fullName.value.trim())) {
                nameErr.style.display = "block";
                isValid = false;
            }

            // EMAIL VALIDATION
            let emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            if (!emailPattern.test(email.value.trim())) {
                emailErr.style.display = "block";
                isValid = false;
            }

            // PASSWORD VALIDATION (letters + digits, min 6 chars)
            let passPattern = /^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$/;
            if (!passPattern.test(password.value.trim())) {
                passErr.style.display = "block";
                isValid = false;
            }

            // STOP FORM IF INVALID
            if (!isValid) {
                e.preventDefault();
            }
        });
