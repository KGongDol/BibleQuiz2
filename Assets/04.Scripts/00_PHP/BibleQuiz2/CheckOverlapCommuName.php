<?php
    
    include("../dbconn.php");

    $commuName = $_POST['Input_CommuName'];

    $sql = "SELECT * FROM BG_Church WHERE commu_name = '$commuName' ";
    $result= mysqli_query($con,$sql);
    $count = mysqli_num_rows($result);

    if($count > 0)
    {
        echo "NickName already exist";
    }
    else
    {
        echo "It is usable NickName";
    }
?>