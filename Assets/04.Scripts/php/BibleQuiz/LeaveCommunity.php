<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $commuNo = $_POST['Input_CommuNo'];

    $sql = "UPDATE BG_User SET church = 1, Devotion = 0 WHERE no = '$userNo' ";
    mysqli_query($con, $sql);
    
    // 탈퇴한 공동체의 인원수 1감소시키기.
    $sql = "SELECT * FROM BG_User WHERE church = '$commuNo'";
    $result =mysqli_query($con,$sql);
    $count = mysqli_num_rows($result);

    $sql = "UPDATE BG_Church SET commu_curmember = commu_curmember-1 WHERE commu_no = '$commuNo' ";
    mysqli_query($con,$sql);

    // 공동체 리더에게 누가 탈퇴했습니다 우편하기

    echo "Success";

    mysqli_close($con);
?>