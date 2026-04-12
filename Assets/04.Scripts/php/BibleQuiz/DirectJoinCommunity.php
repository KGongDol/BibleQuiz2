<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $commuNo = $_POST['Input_CommuNo'];

    $sql = "UPDATE BG_User SET church = '$commuNo', Devotion = 0 WHERE no ='$userNo' ";
    mysqli_query($con,$sql);
    
    $sql = "SELECT * FROM BG_User WHERE church = '$commuNo' ";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    $sql = "UPDATE BG_Church SET commu_curmember = '$count' WHERE commu_no = '$commuNo'";
    mysqli_query($con,$sql);

    echo "Success";

?>