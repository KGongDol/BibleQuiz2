<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $commuNo = $_POST['Input_CommuNo'];

    $sql = "DELETE from BG_Apply WHERE apply_applicant = '$userNo' AND apply_communityid = '$commuNo' ";
    $result= mysqli_query($con, $sql);
    echo "Success";

    mysqli_close($con);
?>