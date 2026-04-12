<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $id = $_POST['Input_Id'];
    $nickname = $_POST['Input_Nickname'];

    $sql = "DELETE FROM BG_DeleteAccount WHERE DA_UserNo = '$userNo' AND DA_Id = '$id' AND DA_Nickname = '$nickname' ";
    $result = mysqli_query($con, $sql);

    if($result != null)
        echo "Success";
?>