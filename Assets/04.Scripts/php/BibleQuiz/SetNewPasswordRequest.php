<?php
    include("../dbconn.php");

    $id = $_POST['Input_ID'];
    $pw = $_POST['Input_PW'];

    $sql = "SELECT PASSWORD('$pw') AS pass";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);
    $pw = $row['pass'];

    $sql = "UPDATE BG_User SET pw = '$pw' WHERE id='$id' ";
    $result = mysqli_query($con, $sql);

    if($result)
    {
        echo "Set New Password Successfully";
    }
    else
    {
        echo "Fail to set New Password";
    }

?>