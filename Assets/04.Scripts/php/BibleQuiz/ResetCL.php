<?php
    include("../dbconn.php");

    $id     = $_POST['Input_id'];
    $nick   = $_POST['Input_nick'];
    
    $sql = "SELECT * FROM BG_User WHERE id = '$id' AND nickname = '$nick'";
    $result =mysqli_query($con,$sql);
    $row = mysqli_fetch_assoc($result);

    $cbl = $row['CBL'];
    if($cbl < 2)
        $tempCBL = 1;
    else
        $tempCBL = $cbl -1;


    $sql = "UPDATE BG_User SET CBL = '$tempCBL' WHERE id = '$id' AND nickname = '$nick' ";
    $result = mysqli_query($con, $sql);

    mysqli_close($con);
?>