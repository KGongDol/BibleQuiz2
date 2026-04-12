<?php
    include("../dbconn.php");

    $applyId = $_POST['Input_ApplyId'];

    $sql = "DELETE FROM BG_Apply WHERE apply_no = '$applyId' ";
    $result =mysqli_query($con, $sql);
    
    if($result != null)
    {
        echo "Success";
    }
    
    // 추후 거절 메세지 우편으로 보내기

    mysqli_close($con);
?>