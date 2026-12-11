# frozen_string_literal: true

require 'kramdown-parser-gfm'

module Kramdown
  # kramdown looks for the parser _config.yml names in here and nowhere else.
  module Parser
    class DocsGfm < GFM
      # The invisible parts of an emoji. GFM counts them as letters, so a link typed by hand would miss the id.
      EMOJI_MARKS = /[\u{FE0F}\u{20E3}\u{200D}]/

      def generate_gfm_header_id(text)
        super(text.gsub(EMOJI_MARKS, ''))
      end
    end
  end
end
