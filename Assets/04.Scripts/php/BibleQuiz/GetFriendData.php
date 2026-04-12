<?php
    include("../dbconn.php");

    $sql = "SELECT * FROM BG_Friend ORDER BY friend_payment ASC, friend_price ASC";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result); 

    for($i = 0; $i< $count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);
        $jsonData_1[$i] = $row[$i]['friend_ability_game'];
        $jsonData_2[$i] = $row[$i]['friend_ability_bible'];
    }

    $JSON['data'] = $row;
    $output = json_encode($JSON,JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";
?>