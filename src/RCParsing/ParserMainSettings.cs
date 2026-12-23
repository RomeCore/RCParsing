using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace RCParsing
{
	/// <summary>
	/// Represents the main settings used by the parser itself, not related to any specific rule or token pattern.
	/// </summary>
	public struct ParserMainSettings
	{
		/// <summary>
		/// The error formatting flags that control how parsing errors are formatted when throwing exceptions.
		/// </summary>
		public ErrorFormattingFlags errorFormattingFlags;

		/// <summary>
		/// The AST factory that is used by parser to produce usable AST.
		/// </summary>
		public Func<ParserContext, ParsedRule, ParsedRuleResultBase>? astFactory;

		/// <summary>
		/// The value indicates whether to keep all errors, including errors that could be cleared when
		/// furtherst error position advances.
		/// </summary>
		public bool keepAllErrors;

		/// <summary>
		/// Size of tabs in spaces, if default or equal to 0, the 4 will be applied.
		/// </summary>
		public int tabSize;

		/// <summary>
		/// Maximum number of last steps that will be displayed in error messages.
		/// </summary>
		public int maxWalkStepsDisplay;
	}
}