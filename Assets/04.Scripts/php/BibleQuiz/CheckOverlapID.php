<?php

    include("../dbconn.php");
    $id = $_POST['Input_Id'];
    
    $sql = "SELECT * FROM BG_User WHERE id = '$id' ";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    if($count > 0)
    {
        // 아이디가 중복됨
        echo "ID is already exist";
    }
    else
    {
        // 아이디가 중복되지 않음
        echo "It is usable ID";
    }
?>