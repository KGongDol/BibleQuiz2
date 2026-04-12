<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_no'];
    $exp    = $_POST['Input_exp'];

    $sql = "SELECT useritem_no as no FROM BG_UserItem WHERE useritem_ownerid = '$userNo' AND useritem_equip = 1 ";
    $result= mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    for($i = 0; $i < $count; $i++)
    {
        $itemArray[$i] = mysqli_fetch_assoc($result);
        $itemNoAry[$i] = $itemArray[$i]['no'];
    }

    for($i = 0; $i < count($itemNoAry); $i++)
    {
        $sql = "SELECT * FROM BG_UserItem WHERE useritem_no = '$itemNoAry[$i]' AND useritem_equip = 1";
        $result = mysqli_query($con, $sql);
        $row = null;
        $row = mysqli_fetch_assoc($result);

        if($row != null)
        {
            $needExp = 200 * $row['useritem_level'];
            $newExp = $exp + $row['useritem_exp'];

            if($newExp >= $needExp)
            {
                $newLevel = $row['useritem_level'] + 1;
                $newExp = $newExp - $needExp;
            }
            else
            {
                $newLevel = $row['useritem_level'];
            }

            $sql = "UPDATE BG_UserItem SET useritem_level = '$newLevel', useritem_exp = '$newExp' WHERE useritem_no = '$itemNoAry[$i]' AND useritem_equip = 1";
            $result= mysqli_query($con, $sql);
        }
    }

    echo "Success";
?>