<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_userNo'];
    $themeNo = $_POST['Input_themeNo'];

    $sql = "UPDATE BG_UserTheme SET usertheme_equip = 0 WHERE usertheme_ownerid = '$userNo'";
    mysqli_query($con, $sql);

    $sql = "UPDATE BG_UserTheme SET usertheme_equip = 1 WHERE usertheme_no = '$themeNo'";
    mysqli_query($con, $sql);

    echo "Success";
?>