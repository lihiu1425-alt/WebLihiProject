

function CheckNameLength()//בדיקת אורך מחרוזת שם
{
    var error = " ";
    var name = document.getElementById("fname").value;//מהטופס
    var len = name.length;
    if (len > 10) {
        error = "אורך לא מתאים ארוך מידי";
        document.getElementById("errormsg").innerHTML = error;
        return false;
    }
    else
        if (len < 2) {
            error = "אורך לא מתאים קצר מידי";
            document.getElementById("errormsg").innerHTML = error;
            return false;
        }
    return true;

}