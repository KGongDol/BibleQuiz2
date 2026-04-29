<?php
    include('../dbconn.php');

    $userNo = $_POST['Input_UserNo'];
    $themeId = $_POST['Input_ThemeId'];

    $sql = "INSERT INTO BG_UserTheme SET usertheme_themeid = '$themeId', usertheme_ownerid = '$userNo', usertheme_level = 1, usertheme_equip = 0 ";
    $result = mysqli_query($con, $sql);

    if($result != null)
    {
        echo "Success";
    }

    mysqli_close($con);
?>