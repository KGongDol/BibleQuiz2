<?php
    include("../dbconn.php");

    $title      = $_POST['Input_Title'];
    $content    = $_POST['Input_Content'];
    $sender     = $_POST['Input_Sender'];
    $receiverCount = $_POST['Input_Receiver_Count'];

    for($i =0; $i<$receiverCount; $i++)
    {
        $receiver = $_POST['Input_Receiver_'.$i];
        $sql    = "INSERT INTO BG_Mail SET mail_title = '$title', mail_content = '$content', mail_receive = '$receiver', mail_send = '$sender' ";
        $result = mysqli_query($con,$sql);
    }

    echo "Success";
    mysqli_close();
    exit;
?>