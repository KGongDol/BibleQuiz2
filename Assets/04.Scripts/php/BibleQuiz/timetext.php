<?php

    include("../dbconn.php");

    $sql = "SELECT * FROM BG_Apply";
    $result = mysqli_query($con, $sql);

    $count= mysqli_num_rows($result);

    for($i =0; $i< $count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);
        $applyDate = $row[$i]['apply_datetime'];

        $datetime = date('Y-m-d H:i:s', time());

        $diff = strtotime($datetime) - strtotime($applyDate);

        $day = floor($diff/86400);
        echo $day;
        echo "\n";
    }



?>