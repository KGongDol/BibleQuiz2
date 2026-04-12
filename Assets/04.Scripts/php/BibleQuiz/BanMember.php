<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $commuNo = $_POST['Input_CommuNo'];

    $sql = "UPDATE BG_User SET church = 1, Devotion = 0 where no = '$userNo'";
    $result= mysqli_query($con, $sql);
    

    $sql = "SELECT * FROM BG_User WHERE church = '$commuNo' ";
    $result= mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    $sql = "UPDATE BG_Church SET commu_curmember = '$count' WHERE commu_no = '$commuNo' ";
    $result= mysqli_query($con, $sql);

    echo "Success";

    // 추후 해당 유저에게 추방 알림 메세지 보내기 기능 추가
    
?>