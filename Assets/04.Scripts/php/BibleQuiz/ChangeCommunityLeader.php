<?php

    include('../dbconn.php');

    $userNo = $_POST['Input_UserNo'];
    $commuNo = $_POST['Input_CommuNo'];

    $sql = "UPDATE BG_Church SET commu_leaderno = '$userNo' WHERE commu_no = '$commuNo' ";
    $result = mysqli_query($con,$sql);

    if($result != null)
    {
        echo "Success";
    }

    // 추후 리더 권한 위임 우편 보내기 기능 추가
    
    mysqli_close($con);
?>