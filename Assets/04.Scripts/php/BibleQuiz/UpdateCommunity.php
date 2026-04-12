<?php
    include("../dbconn.php");

    $commuNo = $_POST['Input_CommuNo'];
    $markNo = $_POST['Input_MarkNo'];
    $commuType = $_POST['Input_CommuType'];
    $conditionType = $_POST['Input_ConditionType'];
    $introduce = $_POST['Input_Introduce'];
    $notice = $_POST['Input_Notice'];

    $sql = "UPDATE BG_Church SET commu_mark = '$markNo', commu_type ='$commuType', commu_conditiontype ='$conditionType', commu_introduce ='$introduce', commu_notice = '$notice' WHERE commu_no = '$commuNo' ";
    $result= mysqli_query($con, $sql);

    if($result != null)
    {
        echo "Success";
    }
?>