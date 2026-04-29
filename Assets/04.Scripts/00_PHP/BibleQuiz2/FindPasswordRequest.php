<?php
    include("../dbconn.php");

    $id     = trim($_POST['Input_ID']);
    $nick   = trim($_POST['Input_Nick']);
    
    $sql    = "SELECT * FROM BG_User WHERE id = '$id' AND nickname = '$nick' ";
    $result = mysqli_query($con, $sql);
    //$row    = mysqli_fetch_assoc($result);
    $count  = mysqli_num_rows($result);

    if($count > 0)
    {
        // 일치하는 계정이 있음
        echo "Find user account";
    }
    else
    {
        // 일치하는 계정이 없음
        echo "Failed to find account";
    }
?>