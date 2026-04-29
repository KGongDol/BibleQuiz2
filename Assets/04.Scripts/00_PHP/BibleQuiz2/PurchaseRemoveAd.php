<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_No'];
    $userId = $_POST['Input_Id'];

    $sql = "UPDATE BG_User SET RemoveAd = 1 WHERE no = '$userNo' AND id = '$userId' ";
    $result = mysqli_query($con,$sql);
    
    if($result != null)
    {
        echo "Success";
        exit();
    }
?>