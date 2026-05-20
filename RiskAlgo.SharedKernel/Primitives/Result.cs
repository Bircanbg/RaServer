using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RiskAlgo.SharedKernel.Primitives;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public List<<Error> Errors { get; } = new();

    protected Result(bool isSuccess, List<<Error>? errors = null)
    {
        IsSuccess = isSuccess;
        if (errors is not null)
            Errors = errors;
    }

    public static Result Success() => new(true);
    public static Result Failure(params Error[] errors) => new(false, errors.ToList());
}

public class Result<T> : Result
{
    public T? Value { get; }

    private Result(T value) : base(true) => Value = value;
    private Result(List<<Error> errors) : base(false, errors) => Value = default;

    public static Result<T> Success(T value) => new(value);
    public new static Result<T> Failure(params Error[] errors) => new(errors.ToList());
}

public record Error(string PropertyName, string Message);