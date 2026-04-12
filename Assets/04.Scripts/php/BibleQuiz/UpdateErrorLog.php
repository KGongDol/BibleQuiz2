<?php
    include("../dbconn.php");

    $content = $_POST['Input_Content'];

    $sql = "INSERT INTO BG_Error SET error_content = '$content' ";
    $result = mysqli_query($con,$sql);
    if($result != null)
    {
        echo "Success";
    }
?>