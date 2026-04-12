<?php
    
    include("../dbconn.php");

    $commuNo = $_POST['Input_CommuNo'];
    $sql = "SELECT * FROM BG_Church WHERE commu_no = '$commuNo' ";
    $result =mysqli_query($con,$sql);
    $row =mysqli_fetch_assoc($result);

    $JSON['data'] = $row;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);

    echo $output;
    echo "\n";
    echo "Success";
    
?>