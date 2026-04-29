<?php
    include("../dbconn.php");

    $sql = "SELECT * FROM BG_ItemData ORDER BY item_payment ASC, item_price ASC";
    $result =mysqli_query($con, $sql);
    $count =mysqli_num_rows($result);

    for($i = 0; $i < $count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);
    }

    $JSON['ItemData'] = $row;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";
    mysqli_close($con);
?>