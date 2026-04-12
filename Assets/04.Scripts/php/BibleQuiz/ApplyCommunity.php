<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $commuNo = $_POST['Input_CommuNo'];
    $introduce = $_POST['Input_Introduce'];
    $nickname = $_POST['Input_Nickname'];

    $sql = "SELECT * FROM BG_Apply WHERE apply_applicant = '$userNo' AND apply_communityid ='$commuNo' ";
    $result =mysqli_query($con,$sql);
    $count= mysqli_num_rows($result);

    if($count > 0)
    {
        mysqli_close($con);
        exit();
    }
    $datetime = date('Y-m-d H:i:s', time());
    $sql = "INSERT INTO BG_Apply SET apply_communityid ='$commuNo', apply_applicant = '$userNo', apply_nickname ='$nickname', apply_introduce='$introduce', apply_datetime= '$datetime' ";
    $result = null;
    $result = mysqli_query($con,$sql);
    if($result != null)
    {
        echo "Success";
    }

    mysqli_close($con);
?>