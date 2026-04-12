<?php
    include("../dbconn.php");

    $no = $_POST['Input_userNo'];
    $skinColor = $_POST['Input_skinColor'];

    // $no = 1;
    // $skinColor = 5;
    $sql = "UPDATE BG_User SET skinColor = '$skinColor' WHERE no = '$no' ";
    $result = mysqli_query($con, $sql);

    if($result)
    {
        echo "Success";
    }

    mysqli_close($con);
?>