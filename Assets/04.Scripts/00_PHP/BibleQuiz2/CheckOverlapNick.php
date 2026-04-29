<?php
    include("../dbconn.php");

    $nick   = trim($_POST['Input_Nick']);

    $sql    = "SELECT * FROM BG_User WHERE nickname = '$nick' ";
    $result = mysqli_query($con, $sql);
    $count  = mysqli_num_rows($result);

    if($count > 0)
    {
        // 닉네임 중복
        echo "NickName already exist";
    }
    else
    {
        // 닉네임 사용가능
        echo "It is usable NickName";
    }
?>