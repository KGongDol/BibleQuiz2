<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $commuNo = $_POST['Input_CommuNo'];

    $sql = "SELECT * FROM BG_Apply WHERE apply_applicant = '$userNo' AND apply_communityid = '$commuNo' ";
    $result = mysqli_query($con,$sql);
    $row = mysqli_fetch_assoc($result);

    if($row != null)
    {
        $JSON['data'] = $row;
        $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
        echo $output;
        echo "\n";
        echo "Success";
    }
    else
    {
        echo "None";
    }

    mysqli_close($con);
?>