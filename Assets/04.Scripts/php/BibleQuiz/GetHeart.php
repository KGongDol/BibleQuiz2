<?php
    include("../dbconn.php");

    $heart = $_POST['Input_Balloon'];
    $userNo = $_POST['Input_UserNo'];

    $sql = "UPDATE BG_User SET heart = heart + '$heart', dailyGetHeart = dailyGetHeart + '$heart' WHERE no = '$userNo' ";
    $result = mysqli_query($con, $sql);
    
    $sql = "SELECT heart, dailyGetHeart FROM BG_User WHERE no = '$userNo' ";
    $result =mysqli_query($con,$sql);
    $row = mysqli_fetch_assoc($result);

    $JSON['data'] = $row;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;

    if($result != null)
        echo "Success";
?>