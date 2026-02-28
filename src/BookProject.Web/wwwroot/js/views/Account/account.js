 

    function myFunction() {
        var x = document.getElementById("exampleInputPassword1");
    if (x.type === "password") {
        x.type = "text";
        } else {
        x.type = "password";
        }
    }
 
 
    function myFunction1() {
        var x = document.getElementById("exampleInputPassword");
    var y = document.getElementById("exampleInputPassword1");
    if (x.type === "password" && y.type==="password") {
        x.type = "text";
    y.type = "text";
        } else {
        x.type = "password";
    y.type = "password";
        }
    }

 