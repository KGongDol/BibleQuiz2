<?php
    include("../dbconn.php");

    $sql = "SELECT * FROM BG_Achievement ORDER BY achieve_type ASC, achieve_goal ASC";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    for($i = 0; $i < $count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);
    }

    $JSON['data'] = $row;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";
    mysqli_close($con);
?>