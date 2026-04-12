<?php
    include("../dbconn.php");

    $userId = $_POST['Input_Id'];
    $userNo = $_POST['Input_No'];
    $heartValue = $_POST['Input_Heart'];

    $sql = "UPDATE BG_User SET heart = heart + '$heartValue' WHERE no = '$userNo' AND id = '$userId' ";
    $result = mysqli_query($con,$sql);

    if($result != null)
    {
        echo "Success";
        exit();
    }
?>