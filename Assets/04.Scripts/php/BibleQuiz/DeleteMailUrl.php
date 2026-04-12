<?php
    
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];

    $sql ="DELETE FROM BG_Mail WHERE mail_receive = '$userNo' AND mail_read = 1 ";
    mysqli_query($con, $sql);
    
    echo "Success";
    
    mysqli_close($con);
?>