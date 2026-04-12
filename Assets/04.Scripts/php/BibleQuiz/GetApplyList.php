<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];

    $datetime = date('Y-m-d H:i:s', time());

    $sql = "SELECT * FROM BG_Apply WHERE apply_applicant = '$userNo' ";
    $result= mysqli_query($con, $sql);

    $count= mysqli_num_rows($result);

    $index = 0;
    for($i = 0; $i < $count; $i++)
    {
        $tempRow = mysqli_fetch_assoc($result);
        $applyDate = $tempRow['apply_datetime'];
        $diff = strtotime($datetime) - strtotime($applyDate);
        $day = floor($diff/86400);
        if($day >= 3)
        {
            $applyNo = $tempRow['apply_no'];
            $sql ="DELETE FROM BG_Apply WHERE apply_no = '$applyNo'";
            mysqli_query($con, $sql);
            continue;
        }
        
        $row[$index] = $tempRow;
        $index++;
    }

    $JSON['data'] = $row;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";

?>