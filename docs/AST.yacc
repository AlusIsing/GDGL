script
    : opt_nls stmts
    ;

opt_nls
    :
    | nls
    ;

nls
    : nls NEWLINE
    | NEWLINE
    ;

stmts
    :
    | stmt nls stmts
    ;

stmt
    : func
    | dclr
    | assign
    | branch
    ;

func
    : del_func
    | say_func
    | load_func
    | place_func
    | display_func
    ;

del_func
    : DELETE IDENTIFIER
    ;

say_func
    : IDENTIFIER COLON sentences
    ;

sentences
    : sentences STRING
    | STRING
    ;

load_func
    : LOAD IDENTIFIER FROM STRING
    ;

place_func
    : PLACE IDENTIFIER TO INTEGER INTEGER
    ;

display_func
    : display_cmd IDENTIFIER
    ;

display_cmd
    : SHOW
    | HIDE
    ;

dclr
    : obj_type IDENTIFIER
    ;

obj_type
    : CHARACTER
    | IMAGE
    | PART
    ;

assign
    : value_assign
    | name_assign
    ;

value_assign
    : IDENTIFIER POSSESSIVE IDENTIFIER IS data_type
    ;

name_assign
    : IDENTIFIER NAMED STRING
    ;

data_type
    : INTEGER
    | STRING
    ;

branch
    : jump
    | choose
    ;

jump
    : TO IDENTIFIER
    ;

choose
    : CHOOSE choose_args
    ;

choose_args
    : choose_arg
    | choose_arg choose_args
    ;

choose_arg
    : STRING opt_jump
    ;

opt_jump
    : jump
    |
    ;
